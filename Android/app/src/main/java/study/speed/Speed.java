package study.speed;
import java.math.BigDecimal;
import java.math.RoundingMode;

public final class Speed {
    public static String convert(String text, boolean reverse) {
        String input = text.trim().replace(',', '.');
        if (!input.matches("[0-9]+(\\.[0-9]+)?")) throw new NumberFormatException();
        BigDecimal v = new BigDecimal(input);
        BigDecimal factor = new BigDecimal("3.6");
        BigDecimal result = reverse ? v.divide(factor, 2, RoundingMode.HALF_UP) : v.multiply(factor);
        return result.stripTrailingZeros().toPlainString();
    }
}
