using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Dispatcher
{
    partial class UcSchedule
    {
        // Поля-контролы
        private Label lblTitle;        // заголовок "График смен"
        private DataGridView dgvData;  // таблица смен
        private Button btn0;           // Добавить смену
        private Button btn1;           // Удалить смену

        private void InitializeComponent()
        {
            // 1. Создание экземпляров
            lblTitle = new Label();
            dgvData = new DataGridView();
            btn0 = new Button();
            btn1 = new Button();

            SuspendLayout();

            // 2. Фон
            BackColor = Color.WhiteSmoke;

            // 3. Заголовок
            lblTitle = Styler.Title("График смен");

            // 4. Таблица
            dgvData.Location = new Point(24, 75);
            dgvData.Size = new Size(950, 430);
            Styler.Grid(dgvData);

            // 5. Ручные колонки (стираются Columns.Clear() в .cs)
            dgvData.Columns.Add("Дата", "Дата");
            dgvData.Columns.Add("Водитель", "Водитель");
            dgvData.Columns.Add("Смена", "Смена");
            dgvData.Columns.Add("Статус", "Статус");

            // 6. btn0 — Добавить смену
            btn0.Text = "Добавить смену";
            btn0.Location = new Point(24, 525);
            btn0.Size = new Size(190, 40);
            Styler.Button(btn0);
            btn0.Click += Action_Click;

            // 7. Добавляем заголовок, таблицу и btn0
            Controls.Add(lblTitle);
            Controls.Add(dgvData);
            Controls.Add(btn0);

            // ⚠️ 8. Layout уже применён — а btn1 настраивается ПОСЛЕ
            ResumeLayout(false);
            PerformLayout();

            // 9. btn1 — Удалить смену (после layout!)
            btn1.Text = "Удалить смену";
            btn1.Location = new Point(229, 525);
            btn1.Size = new Size(190, 40);
            Styler.Button(btn1);
            btn1.Click += Action_Click;
            Controls.Add(btn1);
        }
    }
}