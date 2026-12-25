package study.brackets;

public final class Brackets {
    private Brackets() {}

    // Одна пара скобок окружает всю повторённую строку.
    public static String format(String text, int count, String pair) {
        if (count < 1) throw new IllegalArgumentException("Введите число от 1");
        if ((long) count * text.length() > 10000)
            throw new IllegalArgumentException("Сократите результат до 10 000 символов");
        StringBuilder result = new StringBuilder();
        result.append(pair.charAt(0));
        if (!text.isEmpty()) {
            for (int i = 0; i < count; i++) result.append(text);
        }
        result.append(pair.charAt(1));
        return result.toString();
    }
}
