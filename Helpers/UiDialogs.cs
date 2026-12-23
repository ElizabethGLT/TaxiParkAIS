using System;
using System.Drawing;
using System.Windows.Forms;

namespace TaxiParkAIS.Helpers
{
    // Статический хелпер для диалоговых окон
    public static class UiDialogs
    {
        // Диалог ввода строки.
        // Возвращает введённый текст (Trim) или null, если пользователь нажал «Отмена»/закрыл окно.
        // initialValue — начальное значение поля (по умолчанию пусто).
        public static string Ask(string title, string prompt, string initialValue = "")
        {
            using (Form f = new Form()) // using — форма автоматически освободит ресурсы (Dispose) после выхода
            {
                // 1. Настройка самой формы-диалога
                f.Text = title;                                      // заголовок окна
                f.FormBorderStyle = FormBorderStyle.FixedDialog;     // фиксированная рамка диалога
                f.StartPosition = FormStartPosition.CenterParent;    // по центру родительского окна
                f.ClientSize = new Size(420, 145);                   // размер клиентской области
                f.MaximizeBox = false;                               // нельзя развернуть
                f.MinimizeBox = false;                               // нельзя свернуть

                // 2. Подпись с вопросом
                Label l = new Label
                {
                    Text = prompt,
                    Left = 14,
                    Top = 14,
                    Width = 390,
                    Height = 36
                };

                // 3. Поле ввода с начальным значением
                TextBox t = new TextBox
                {
                    Left = 14,
                    Top = 53,
                    Width = 390,
                    Text = initialValue
                };

                // 4. Кнопка «Сохранить» — DialogResult.OK
                Button ok = new Button
                {
                    Text = "Сохранить",
                    Left = 224,
                    Top = 94,
                    Width = 85,
                    DialogResult = DialogResult.OK // при клике форма закроется с результатом OK
                };

                // 5. Кнопка «Отмена» — DialogResult.Cancel
                Button cancel = new Button
                {
                    Text = "Отмена",
                    Left = 319,
                    Top = 94,
                    Width = 85,
                    DialogResult = DialogResult.Cancel
                };

                // 6. Добавляем контролы на форму
                f.Controls.AddRange(new Control[] { l, t, ok, cancel });

                // 7. Enter = «Сохранить», Esc = «Отмена»
                f.AcceptButton = ok;
                f.CancelButton = cancel;

                // 8. Показываем модально; если OK — возвращаем текст без пробелов, иначе null
                return f.ShowDialog() == DialogResult.OK ? t.Text.Trim() : null;
            }
        }

        // Диалог подтверждения (Да/Нет). Возвращает true, если пользователь выбрал «Да».
        public static bool Confirm(string message)
        {
            return MessageBox.Show(
                message,
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        // Диалог ввода целого числа.
        // Возвращает число или 0 при отмене/неверном вводе.
        public static int AskInt(string title, string prompt, int defaultValue = 0)
        {
            int n;

            // Если defaultValue = 0 — начальное значение пустое, иначе строка с числом
            string s = Ask(title, prompt, defaultValue == 0 ? "" : defaultValue.ToString());

            // Если отменили (null) или ввели не число — возвращаем 0
            if (s == null || !Int32.TryParse(s, out n))
                return 0;

            return n;
        }
    }
}