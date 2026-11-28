using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.RegularExpressions;

namespace Codepass
{
    static class CodeExtractor
    {
        const int MaxFilterLines = 64;
        const int MaxFilterText = 16384;
        const int MaxFilterMatchMilliseconds = 1000;
        const int MaxSingleRegexMilliseconds = 200;

        // 从任意文本中提取验证码; 找不到返回 null
        public static string Extract(string text, int minLen, int maxLen)
        {
            if (text == null) return null;
            string s = text.Trim();
            if (s.Length == 0) return null;

            int min = minLen; if (min < 1) min = 1;
            int max = maxLen; if (max < min) max = min;

            // 1) 整体就是纯验证码
            if (IsCode(s, min, max)) return s;

            // 2) JSON: {"code":"123456"}
            string c = JsonGetString(s, "code");
            if (c != null && IsCode(c.Trim(), min, max)) return c.Trim();

            // 2.5) 明确验证码上下文（含 G- 前缀、验证码前置句式、繁体）
            string explicitCode = ExtractExplicit(s, min, max);
            if (explicitCode != null) return explicitCode;

            string folded = FoldTraditional(s);

            // 3) 关键词上下文 (code 加词边界, 避免 encode / barcode 之类误命中)
            string kw = @"(验证码|校验码|安全代码|安全码|动态码|动态密码|短信码|一次性密码|确认码|认证码|登录码|verification\s*code|security\s*code|one[-\s]*time\s*(?:code|password)|confirmation\s*code|sign[-\s]*in\s*code|login\s*code|single[-\s]*use\s*code|\bOTP\b|\bcode\b|密码)[^\d]{0,12}(?:[Gg]-)?(?<!\d)([0-9]{" + min + "," + max + @"})(?!\d)";
            Match m = Regex.Match(folded, kw, RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(200));
            if (m.Success) return m.Groups[2].Value;

            // 明确写出“验证码”的短信优先保留，即使正文末尾附带运营商反诈提醒。
            // 通知类短信只在进入无关键词数字回退前过滤，避免误伤真实验证码。
            if (IsInformationalSms(folded)) return null;

            // 4) 回退: 独立 4~8 位数字; 优先 6 位(验证码最常见), 否则取最后一个。
            // 日期年份(如 2027.01.12 的 2027)及邮箱地址/URL 内的数字不参与回退。
            MatchCollection ms = Regex.Matches(s, @"(?<!\d)(\d{" + min + "," + max + @"})(?!\d)");
            List<Match> fallback = new List<Match>();
            foreach (Match candidate in ms)
                if (!IsDateYear(s, candidate) && !IsAddressOrUrlNumber(s, candidate)) fallback.Add(candidate);
            if (fallback.Count > 0)
            {
                for (int i = fallback.Count - 1; i >= 0; i--)
                    if (fallback[i].Groups[1].Value.Length == 6) return fallback[i].Groups[1].Value;
                return fallback[fallback.Count - 1].Groups[1].Value;
            }

            return null;
        }

        // 邮件主题优先路径只接受明确的验证码上下文，不让主题工单号抢占正文。
        public static string ExtractExplicit(string text, int min, int max)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            string trimmed = text.Trim();
            if (IsCode(trimmed, min, max)) return trimmed;
            Match prefixed = Regex.Match(trimmed, @"^[Gg]-([0-9]{" + min + "," + max + @"})$");
            if (prefixed.Success) return prefixed.Groups[1].Value;
            string folded = FoldTraditional(text);
            const string keywordPattern = @"(?:验证码|校验码|安全代码|安全码|动态码|动态密码|短信码|一次性密码|确认码|认证码|登录码|verification\s*code|security\s*code|one[-\s]*time\s*(?:code|password)|confirmation\s*code|sign[-\s]*in\s*code|login\s*code|single[-\s]*use\s*code|authentication\s*code|google\s*code|\bOTP\b)";
            Match m = Regex.Match(folded, keywordPattern + @"\s*(?:is|为|是)?\s*[:：=]?\s*(?:[Gg]-)?(?<!\d)([0-9]{" + min + "," + max + @"})(?!\d)",
                RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(200));
            if (m.Success) return m.Groups[1].Value;
            Match leading = Regex.Match(folded, @"(?<![0-9A-Za-z])(?:[Gg]-)?([0-9]{" + min + "," + max + @"})(?!\d)\s*(?:is\b|是|为)[^\r\n]{0,40}?" + keywordPattern,
                RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(200));
            return leading.Success ? leading.Groups[1].Value : null;
        }

        /// <summary>
        /// 判断短信是否命中用户配置的信息过滤规则。关键字和正则均按行处理，任一命中即过滤。
        /// </summary>
        public static bool IsFiltered(string text, string keywordLines, string regexLines)
        {
            if (String.IsNullOrEmpty(text)) return false;
            if ((keywordLines ?? "").Length + (regexLines ?? "").Length > MaxFilterText) return false;

            string[] keywords = SplitLines(keywordLines);
            int keywordCount = Math.Min(keywords.Length, MaxFilterLines);
            for (int i = 0; i < keywordCount; i++)
            {
                string keyword = keywords[i].Trim();
                if (keyword.Length > 0
                    && text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    return true;
            }

            string[] patterns = SplitLines(regexLines);
            int patternCount = Math.Min(patterns.Length, MaxFilterLines);
            Stopwatch filterClock = Stopwatch.StartNew();
            for (int i = 0; i < patternCount; i++)
            {
                string pattern = patterns[i].Trim();
                if (pattern.Length == 0) continue;
                int remaining = MaxFilterMatchMilliseconds - (int)filterClock.ElapsedMilliseconds;
                if (remaining <= 0) break;
                try
                {
                    int timeout = Math.Min(MaxSingleRegexMilliseconds, remaining);
                    Regex regex = new Regex(pattern, RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(timeout));
                    if (regex.IsMatch(text)) return true;
                }
                catch (ArgumentException)
                {
                    // 界面保存和导入会拦截无效正则；手工修改配置时跳过坏规则，不能阻断收短信。
                }
                catch (RegexMatchTimeoutException)
                {
                    // 防止复杂正则占用收短信线程；超时规则按未命中处理。
                }
            }
            return false;
        }

        /// <summary>
        /// 接收关键字闸门：留空表示全部收取；非空时须命中任一行才收取（不区分大小写的包含判定）。
        /// </summary>
        public static bool MatchesAcceptKeywords(string text, string keywordLines)
        {
            if ((keywordLines ?? "").Trim().Length == 0) return true;
            string value = FoldTraditional(text ?? "");
            string[] keywords = SplitLines(keywordLines);
            int count = Math.Min(keywords.Length, MaxFilterLines);
            for (int i = 0; i < count; i++)
            {
                string keyword = FoldTraditional(keywords[i].Trim());
                if (keyword.Length > 0 && value.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }

        /// <summary>只校验关键字行的条数和长度；过滤关键字与接收关键字共用，错误文案按 label 区分。</summary>
        public static bool ValidateKeywordLines(string keywordLines, string label, out string error)
        {
            error = null;
            string text = keywordLines ?? "";
            if (text.Length > MaxFilterText)
            {
                error = label + "总长度不能超过 " + MaxFilterText + " 个字符。";
                return false;
            }
            string[] keywords = SplitLines(keywordLines);
            if (keywords.Length > MaxFilterLines)
            {
                error = label + "最多支持 " + MaxFilterLines + " 行。";
                return false;
            }
            for (int i = 0; i < keywords.Length; i++)
            {
                if (keywords[i].Trim().Length > 1024)
                {
                    error = "第 " + (i + 1) + " 条" + label + "不能超过 1024 个字符。";
                    return false;
                }
            }
            return true;
        }

        /// <summary>校验用户配置的过滤规则，返回面向用户的错误信息。</summary>
        public static bool ValidateFilters(string keywordLines, string regexLines, out string error)
        {
            string keywordText = keywordLines ?? "";
            string regexText = regexLines ?? "";
            if (keywordText.Length + regexText.Length > MaxFilterText)
            {
                error = "过滤规则总长度不能超过 " + MaxFilterText + " 个字符。";
                return false;
            }
            if (!ValidateKeywordLines(keywordLines, "过滤关键字", out error)) return false;

            string[] patterns = SplitLines(regexLines);
            if (patterns.Length > MaxFilterLines)
            {
                error = "过滤正则最多支持 " + MaxFilterLines + " 行。";
                return false;
            }
            for (int i = 0; i < patterns.Length; i++)
            {
                string pattern = patterns[i].Trim();
                if (pattern.Length == 0) continue;
                if (pattern.Length > 1024)
                {
                    error = "第 " + (i + 1) + " 条正则表达式不能超过 1024 个字符。";
                    return false;
                }
                try { new Regex(pattern, RegexOptions.IgnoreCase, TimeSpan.FromMilliseconds(200)); }
                catch (ArgumentException ex)
                {
                    error = "第 " + (i + 1) + " 条正则表达式无效：" + ex.Message;
                    return false;
                }
            }
            return true;
        }

        static string[] SplitLines(string value)
        {
            return (value ?? "").Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
        }

        // 这类通知通常含有 10010、00、日期或办理代码，但不是验证码短信。
        // 只对较长正文和成组的明确通知语义拦截，避免影响普通验证码短信。
        static bool IsInformationalSms(string text)
        {
            if (text == null || text.Length < 60) return false;
            bool antiFraud = text.IndexOf("电信网络诈骗", StringComparison.OrdinalIgnoreCase) >= 0;
            bool overseasService = text.IndexOf("关闭境外", StringComparison.OrdinalIgnoreCase) >= 0
                && (text.IndexOf("发送短信", StringComparison.OrdinalIgnoreCase) >= 0
                    || text.IndexOf("客服热线", StringComparison.OrdinalIgnoreCase) >= 0);
            bool serviceInstruction = text.IndexOf("发送短信", StringComparison.OrdinalIgnoreCase) >= 0
                && text.IndexOf("办理", StringComparison.OrdinalIgnoreCase) >= 0
                && text.IndexOf("客服", StringComparison.OrdinalIgnoreCase) >= 0;
            bool marketing = text.IndexOf("优惠活动", StringComparison.OrdinalIgnoreCase) >= 0
                && (text.IndexOf("退订", StringComparison.OrdinalIgnoreCase) >= 0
                    || text.IndexOf("回复", StringComparison.OrdinalIgnoreCase) >= 0);
            return antiFraud || overseasService || serviceInstruction || marketing;
        }

        // 只拦“年份 + 日期分隔”这一种形态：2027.01 / 2027-1 / 2027/1 / 2027年。
        // 后面是句号、空格等其它情形不受影响（例如“验证码 2027。请勿泄露”）。
        static bool IsDateYear(string text, Match match)
        {
            string value = match.Groups[1].Value;
            if (value.Length != 4 || (value[0] != '1' && value[0] != '2')) return false;
            int end = match.Index + match.Length;
            if (end >= text.Length) return false;
            char next = text[end];
            if (next == '年') return true;
            return (next == '.' || next == '-' || next == '/') && end + 1 < text.Length && text[end + 1] >= '0' && text[end + 1] <= '9';
        }

        // 排除邮箱地址（如 123456@qq.com）和 URL（https://... / www.）里的数字，防止误作兜底验证码。
        static bool IsAddressOrUrlNumber(string text, Match match)
        {
            int left = match.Index;
            while (left > 0 && IsUrlOrEmailChar(text[left - 1])) left--;
            int right = match.Index + match.Length;
            while (right < text.Length && IsUrlOrEmailChar(text[right])) right++;
            string token = text.Substring(left, right - left);
            return token.IndexOf('@') >= 0
                || token.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || token.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || token.StartsWith("www.", StringComparison.OrdinalIgnoreCase);
        }

        static bool IsUrlOrEmailChar(char c)
        {
            return (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z') || (c >= '0' && c <= '9')
                || c == '.' || c == '_' || c == '%' || c == '+' || c == '-' || c == ':'
                || c == '/' || c == '?' || c == '&' || c == '=' || c == '~' || c == '#' || c == '@';
        }

        // 保持 1:1 字符长度的常见繁简映射，统一支持繁体中文验证码邮件与短信。
        internal static string FoldTraditional(string text)
        {
            if (string.IsNullOrEmpty(text)) return text ?? "";
            char[] buffer = null;
            for (int i = 0; i < text.Length; i++)
            {
                char mapped = MapTraditionalChar(text[i]);
                if (mapped != text[i])
                {
                    if (buffer == null) buffer = text.ToCharArray();
                    buffer[i] = mapped;
                }
            }
            return buffer == null ? text : new string(buffer);
        }

        static char MapTraditionalChar(char c)
        {
            switch (c)
            {
                case '驗': return '验';
                case '證': return '证';
                case '碼': return '码';
                case '動': return '动';
                case '態': return '态';
                case '確': return '确';
                case '認': return '认';
                case '單': return '单';
                case '號': return '号';
                case '郵': return '邮';
                case '帳': return '账';
                case '戶': return '户';
                case '訊': return '讯';
                case '簡': return '简';
                case '電': return '电';
                case '腦': return '脑';
                case '網': return '网';
                case '絡': return '络';
                case '詐': return '诈';
                case '騙': return '骗';
                case '關': return '关';
                case '閉': return '闭';
                case '發': return '发';
                case '熱': return '热';
                case '線': return '线';
                case '辦': return '办';
                case '優': return '优';
                case '訂': return '订';
                case '復': return '复';
                case '錄': return '录';
                case '登': return '登';
                case '進': return '进';
                case '請': return '请';
                case '您': return '您';
                case '為': return '为';
                case '個': return '个';
                default: return c;
            }
        }

        static bool IsCode(string s, int min, int max)
        {
            if (s == null) return false;
            if (s.Length < min || s.Length > max) return false;
            for (int i = 0; i < s.Length; i++)
                if (s[i] < '0' || s[i] > '9') return false;
            return true;
        }

        // 轻量 JSON 取字符串字段 (不引第三方库)
        public static string JsonGetString(string json, string key)
        {
            if (json == null) return null;
            string pat = "\"" + key + "\"";
            int from = 0;
            int i = -1;
            while (true)
            {
                i = json.IndexOf(pat, from, StringComparison.Ordinal);
                if (i < 0) return null;
                int after = i + pat.Length;
                int j = after;
                while (j < json.Length && char.IsWhiteSpace(json[j])) j++;
                if (j < json.Length && json[j] == ':') break;   // 必须后跟冒号才算真正的键
                from = after;
            }
            i = json.IndexOf(':', i + pat.Length);
            if (i < 0) return null;
            i++;
            while (i < json.Length && char.IsWhiteSpace(json[i])) i++;
            if (i >= json.Length || json[i] != '"') return null;
            i++;
            StringBuilder sb = new StringBuilder();
            for (; i < json.Length; i++)
            {
                char ch = json[i];
                if (ch == '\\')
                {
                    i++;
                    if (i >= json.Length) break;
                    char e = json[i];
                    switch (e)
                    {
                        case 'n': sb.Append('\n'); break;
                        case 't': sb.Append('\t'); break;
                        case 'r': sb.Append('\r'); break;
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'u':
                            if (i + 4 < json.Length)
                            {
                                string hex = json.Substring(i + 1, 4);
                                try { sb.Append((char)Convert.ToInt32(hex, 16)); } catch { }
                                i += 4;
                            }
                            break;
                        default: sb.Append(e); break;
                    }
                }
                else if (ch == '"') break;
                else sb.Append(ch);
            }
            return sb.ToString();
        }
    }
}
