package com.codepass.lsposed;

import java.util.regex.Matcher;
import java.util.regex.Pattern;

/**
 * 短信验证码提取规则。
 * hook（com.android.phone 进程）与设置页“模拟短信测试”共用，保证测试结果与真实转发使用同一套识别逻辑。
 */
public final class CodeExtractor {
    private CodeExtractor() {
    }

    public static String extract(String text, int minLen, int maxLen) {
        int min = Math.max(1, Math.min(32, minLen));
        int max = Math.max(1, Math.min(32, maxLen));
        if (max < min) {
            max = min;
        }

        String bounds = "[0-9]{" + min + "," + max + "}";
        String keywords = "(验证码|驗證碼|校验码|校驗碼|安全代码|安全碼|安全码|动态码|動態碼|动态密码|一次性密码|一次性密碼|确认码|確認碼|verification\\s*code|security\\s*code|one[-\\s]*time\\s*(?:code|password)|confirmation\\s*code|sign[-\\s]*in\\s*code|single[-\\s]*use\\s*code|google\\s*code|code|otp)";
        Pattern keyword = Pattern.compile(
                "(?i)" + keywords + "[^0-9]{0,12}(?:G-)?(" + bounds + ")(?![0-9])");
        Matcher first = keyword.matcher(text);
        if (first.find()) {
            return first.group(2);
        }

        Pattern leading = Pattern.compile(
                "(?i)(?:^|[^0-9A-Za-z])(?:G-)?(" + bounds + ")(?![0-9])\\s*(?:is\\b|是|為|为)[^\\r\\n]{0,40}?" + keywords);
        Matcher second = leading.matcher(text);
        if (second.find()) {
            return second.group(1);
        }

        Matcher fallback = Pattern.compile("(^|[^0-9])(" + bounds + ")([^0-9]|$)").matcher(text);
        return fallback.find() ? fallback.group(2) : "";
    }
}
