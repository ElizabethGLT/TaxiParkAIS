using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Dispatcher
{
    partial class UcActiveOrders
    {
        // Поля-контролы
        private Label lblTitle;        // заголовок "Активные заказы"
        private DataGridView dgvData;  // таблица заказов
        private Button btn0;           // Отменить заказ
        private Button btn1;           // Переназначить водителя
        private Button btn2;           // Связаться с водителем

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
            lblTitle = Styler.Title("Активные заказы");

            // 4. Таблица
            dgvData.Location = new Point(24, 75);
            dgvData.Size = new Size(950, 430);
            Styler.Grid(dgvData);

            // 5. Ручные колонки (стираются Columns.Clear() в .cs)
            dgvData.Columns.Add("Номер", "Номер");
            dgvData.Columns.Add("Клиент", "Клиент");
            dgvData.Columns.Add("Адрес подачи", "Адрес подачи");
            dgvData.Columns.Add("Адрес назначения", "Адрес назначения");
            dgvData.Columns.Add("Водитель", "Водитель");
            dgvData.Columns.Add("Статус", "Статус");

            // 6. Кнопки
            btn0.Text = "Отменить заказ";
            btn0.Location = new Point(24, 525);
            btn0.Size = new Size(190, 40);
            Styler.Button(btn0);
            btn0.Click += Action_Click;

            btn1.Text = "Переназначить водителя";
            btn1.Location = new Point(229, 525);
            btn1.Size = new Size(190, 40);
            Styler.Button(btn1);
            btn1.Click += Action_Click;

            btn2.Text = "Связаться с водителем";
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