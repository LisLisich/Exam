import study.brackets.Brackets;

public class CheckBrackets {
    public static void main(String[] args) {
        for (String pair : new String[]{"<>","()","[]","{}"}) {
            check("аб", 3, pair, pair.charAt(0) + "абабаб" + pair.charAt(1));
        }
        check("Я", 1, "[]", "[Я]");
        check("a ", 2, "()", "(a a )");
        check("", 3, "{}", "{}");
        for (int n : new int[]{0, -1, 10001, Integer.MAX_VALUE}) {
            try {
                Brackets.format("x", n, "()");
                throw new AssertionError("Invalid count accepted");
            } catch (IllegalArgumentException expected) { }
        }
        System.out.println("OK: 11/11");
    }
    static void check(String s, int n, String pair, String expected) {
        if (!Brackets.format(s, n, pair).equals(expected)) throw new AssertionError(expected);
    }
}
