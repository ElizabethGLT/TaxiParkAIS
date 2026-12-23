using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Admin
{
    partial class UcManageEmployees
    {
        // Поля-контролы
        private Label lblTitle;        // заголовок "Сотрудники"
        private DataGridView dgvData;  // таблица сотрудников
        private Button btn0;           // Добавить
        private Button btn1;           // Уволить (отключить)
        private Button btn2;           // Назначить роль

        private void InitializeComponent()
        {
            // 1. Создание экземпляров
            lblTitle = new Label();
            dgvData = new DataGridView();
            btn0 = new Button();
            btn1 = new Button();
            btn2 = new Button();

            SuspendLayout();

            // 2. Фон
            BackColor = Color.WhiteSmoke;

            // 3. Заголовок
            lblTitle = Styler.Title("Сотрудники");

            // 4. Таблица
            dgvData.Location = new Point(24, 75);
            dgvData.Size = new Size(950, 430);
            Styler.Grid(dgvData); // единый стиль

            // 5. Ручные колонки (стираются Columns.Clear() в .cs)
            dgvData.Columns.Add("ID", "ID");
            dgvData.Columns.Add("ФИО", "ФИО");
            dgvData.Columns.Add("Логин", "Логин");
            dgvData.Columns.Add("Роль", "Роль");
            dgvData.Columns.Add("Статус", "Статус");

            // 6. Кнопки
            btn0.Text = "Добавить";
            btn0.Location = new Point(24, 525);
            btn0.Size = new Size(190, 40);
            Styler.Button(btn0);
            btn0.Click += Action_Click;

            btn1.Text = "Уволить";
            btn1.Location = new Point(229, 525);
            btn1.Size = new Size(190, 40);
            Styler.Button(btn1);
            btn1.Click += Action_Click;

            btn2.Text = "Назначить роль";
            btn2.Location = new Point(434, 525);
            btn2.Size = new Size(190, 40);
            Styler.Button(btn2);
            btn2.Click += Action_Click;

            // 7. Добавляем всё на UserControl
            Controls.Add(lblTitle);
            Controls.Add(dgvData);
            Controls.Add(btn0);
            Controls.Add(btn1);
            Controls.Add(btn2);

            ResumeLayout(false);
            PerformLayout();
        }
    }
}