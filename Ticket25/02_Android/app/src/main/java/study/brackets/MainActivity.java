package study.brackets;

import android.app.Activity;
import android.graphics.Color;
import android.os.Bundle;
import android.view.View;
import android.widget.*;
import java.util.ArrayList;

public class MainActivity extends Activity {
    private EditText text, count;
    private ListView list;
    private ArrayAdapter<String> adapter;
    private ArrayList<String> items;
    private int themeNumber;

    @Override public void onCreate(Bundle state) {
        super.onCreate(state);
        setContentView(R.layout.main);
        View root = findViewById(R.id.root);
        int p = root.getPaddingLeft();
        root.setOnApplyWindowInsetsListener((v, insets) -> {
            v.setPadding(p + insets.getSystemWindowInsetLeft(), p + insets.getSystemWindowInsetTop(),
                    p + insets.getSystemWindowInsetRight(), p + insets.getSystemWindowInsetBottom());
            return insets;
        });
        text = findViewById(R.id.text);
        count = findViewById(R.id.count);
        list = findViewById(R.id.list);
        items = state == null ? new ArrayList<>() : state.getStringArrayList("items");
        if (items == null) items = new ArrayList<>();
        adapter = new ArrayAdapter<>(this, android.R.layout.simple_list_item_1, items);
        list.setAdapter(adapter);

        for (int id : new int[]{R.id.angle, R.id.round, R.id.square, R.id.curly}) {
            Button button = findViewById(id);
            button.setOnClickListener(v -> addItem(button.getText().toString()));
        }
        findViewById(R.id.clear).setOnClickListener(v -> adapter.clear());
        Button first = findViewById(R.id.theme1);
        Button second = findViewById(R.id.theme2);
        paint(first, 1);
        paint(second, 2);
        first.setOnClickListener(v -> setFieldColors(1));
        second.setOnClickListener(v -> setFieldColors(2));
        if (state != null) setFieldColors(state.getInt("themeNumber"));
    }

    private void addItem(String pair) {
        try {
            int n = Integer.parseInt(count.getText().toString().trim());
            String result = Brackets.format(text.getText().toString(), n, pair);
            count.setError(null);
            adapter.add(result);
            list.setSelection(adapter.getCount() - 1);
        } catch (NumberFormatException e) {
            count.setError("Введите целое положительное число");
        } catch (IllegalArgumentException e) {
            count.setError(e.getMessage());
        }
    }

    // Кнопка-образец и оба поля получают одинаковые цвета.
    private void paint(TextView view, int number) {
        int fg = Color.parseColor(number == 1 ? "#123860" : "#FFF4D9");
        int bg = Color.parseColor(number == 1 ? "#D5EBFF" : "#663350");
        view.setBackgroundTintList(null);
        view.setBackgroundColor(bg);
        view.setTextColor(fg);
        view.setHintTextColor(fg);
    }

    private void setFieldColors(int number) {
        if (number == 0) return;
        themeNumber = number;
        paint(text, number);
        paint(count, number);
    }

    @Override protected void onSaveInstanceState(Bundle out) {
        // Не переполняем Bundle при длинной истории.
        int size = 0;
        for (String item : items) size += item.length() + 8;
        if (size < 100000) out.putStringArrayList("items", items);
        out.putInt("themeNumber", themeNumber);
        super.onSaveInstanceState(out);
    }
}
