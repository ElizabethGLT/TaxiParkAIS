using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Dispatcher
{
    partial class UcNewOrder
    {
        // Поля-контролы
        private Label lblTitle, l1, l2, l3, l4, l5, l6, l7; // заголовок + 7 подписей
        private TextBox txtPickup, txtDestination, txtDistance, txtCost;
        private ComboBox cmbTariff, cmbPayment, cmbDriver;
        private Button btnCreate, btnClear;

        private void InitializeComponent()
        {
            // 1. Создание экземпляров
            lblTitle = new Label();
            l1 = new Label(); l2 = new Label(); l3 = new Label(); l4 = new Label();
            l5 = new Label(); l6 = new Label(); l7 = new Label();
            txtPickup = new TextBox();
            txtDestination = new TextBox();
            txtDistance = new TextBox();
            txtCost = new TextBox();
            cmbTariff = new ComboBox();
            cmbPayment = new ComboBox();
            cmbDriver = new ComboBox();
            btnCreate = new Button();
            btnClear = new Button();

            SuspendLayout();

            // 2. Фон
            BackColor = Color.WhiteSmoke;

            // 3. Заголовок
            lblTitle = Styler.Title("Новый заказ");

            // 4. Подписи — циклом по трём массивам
            Label[] ls = { l1, l2, l3, l4, l5, l6, l7 };
            string[] ts = { "Адрес подачи", "Адрес назначения", "Тариф", "Расстояние (км)",
                            "Стоимость", "Способ оплаты", "Водитель" };
            int[] xs = { 24, 24, 24, 24, 500, 500, 500 }; // X: левая/правая колонка
            int[] ys = { 100, 180, 260, 340, 100, 180, 260 }; // Y: шаг 80

            for (int i = 0; i < ls.Length; i++)
            {
                ls[i].Text = ts[i];
                ls[i].Location = new Point(xs[i], ys[i]);
                ls[i].AutoSize = true;
                Controls.Add(ls[i]);
            }

            // 5. Поля ввода/выбора — тоже циклом
            Control[] cs = { txtPickup, txtDestination, cmbTariff, txtDistance,
                             txtCost, cmbPayment, cmbDriver };
            for (int i = 0; i < cs.Length; i++)
            {
                cs[i].Location = new Point(xs[i], ys[i] + 25); // на 25 px ниже подписи
                cs[i].Size = new Size(360, 32);
                Controls.Add(cs[i]);
            }

            // 6. Стили
            Styler.Text(txtPickup);
            Styler.Text(txtDestination);
            Styler.Combo(cmbTariff);
            Styler.Text(txtDistance);
            Styler.Text(txtCost);
            txtCost.ReadOnly = true; // стоимость считается автоматически
            Styler.Combo(cmbPayment);
            Styler.Combo(cmbDriver);

            // 7. ЗАПОЛНЕНИЕ ComboBox'ов ЗАГЛУШКАМИ
            cmbTariff.Items.AddRange(new object[] { "Эконом", "Комфорт", "Бизнес" });
            cmbTariff.SelectedIndex = 0;
            cmbPayment.Items.AddRange(new object[] { "Наличные", "Банковская карта", "Безналичный расчет" });
            cmbPayment.SelectedIndex = 0;
            cmbDriver.Items.AddRange(new object[] { "Иванов И.И.", "Петров П.П.", "Сидоров С.С." });
            cmbDriver.SelectedIndex = 0;

            // 8. Пересчёт при изменении расстояния
            txtDistance.TextChanged += Distance_Changed;

            // 9. Кнопки
            btnCreate.Text = "Создать заказ";
            btnCreate.Location = new Point(24, 430);
            btnCreate.Size = new Size(180, 42);
            Styler.Button(btnCreate);
            btnCreate.Click += Create_Click;

            btnClear.Text = "Очистить";
            btnClear.Location = new Point(220, 430);
            btnClear.Size = new Size(150, 42);
            Styler.Button(btnClear);
            btnClear.Click += Clear_Click;

            // 10. Добавляем заголовок и кнопки (поля и подписи уже добавлены в циклах)
            Controls.Add(lblTitle);
            Controls.Add(btnCreate);
            Controls.Add(btnClear);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}