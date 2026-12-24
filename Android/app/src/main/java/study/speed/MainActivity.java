package study.speed;

import android.app.Activity;
import android.os.Bundle;
import android.widget.*;
import java.util.ArrayList;

public class MainActivity extends Activity {
    private ArrayList<String> rows;
    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        setContentView(R.layout.main);
        EditText input = findViewById(R.id.value);
        Switch reverse = findViewById(R.id.reverse);
        ListView list = findViewById(R.id.history);
        rows = state == null ? new ArrayList<>() : state.getStringArrayList("rows");
        ArrayAdapter<String> adapter = new ArrayAdapter<>(this, android.R.layout.simple_list_item_1, rows);
        list.setAdapter(adapter);
        reverse.setOnCheckedChangeListener((button, checked) ->
                input.setHint(checked ? "Скорость, км/ч" : "Скорость, м/с"));
        findViewById(R.id.calculate).setOnClickListener(v -> {
            String text = input.getText().toString();
            boolean inv = reverse.isChecked();
            try {
                String result = Speed.convert(text, inv);
                adapter.insert(text + (inv ? " км/ч = " : " м/с = ") + result + (inv ? " м/с" : " км/ч"), 0);
                input.setError(null);
                list.setSelection(0);
            } catch (NumberFormatException e) {
                input.setError("Введите неотрицательное число");
            }
        });
        findViewById(R.id.clear).setOnClickListener(v -> adapter.clear());
    }
    @Override protected void onSaveInstanceState(Bundle out) {
        out.putStringArrayList("rows", rows);
        super.onSaveInstanceState(out);
    }
}
