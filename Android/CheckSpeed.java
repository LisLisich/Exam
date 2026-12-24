import study.speed.Speed;
public class CheckSpeed {
    public static void main(String[] args) {
        String[][] cases = {{"5","18"},{"2","7.2"},{"7","25.2"},{"36","10"},{"7,2","2"},{"0","0"},{"1","0.28"}};
        for (int i=0; i<cases.length; i++)
            if (!Speed.convert(cases[i][0], i>=3).equals(cases[i][1])) throw new AssertionError(i);
        for (String x : new String[]{"", "1..2", "-1"}) {
            try { Speed.convert(x,false); throw new AssertionError(x); }
            catch (NumberFormatException expected) {}
        }
        System.out.println("10 OK");
    }
}
