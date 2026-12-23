using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers; // Styler — общие стили (цвета, оформление кнопок)

namespace TaxiParkAIS.Forms
{
    // Вторая часть partial-класса DispatcherForm: описание визуальных контролов
    partial class DispatcherForm
    {
        // Поля-контролы
        private Panel pnlMenu, pnlContent; // pnlMenu — левое меню, pnlContent — область контента
        private Label lblBrand;            // логотип "TAXI PARK"
        private Button btn0;               // раздел 0: новый заказ
        private Button btn1;               // раздел 1: активные заказы
        private Button btn2;               // раздел 2: выпуск на линию
        private Button btn3;               // раздел 3: график смен
        private Button btn4;               // кнопка «Выйти»

        // Создаёт контролы, настраивает свойства и добавляет на форму
        // Вызывается из конструктора DispatcherForm()
        private void InitializeComponent()
        {
            // 1. Создание экземпляров контролов
            pnlMenu = new Panel();
            pnlContent = new Panel();
            lblBrand = new Label();
            btn0 = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btn4 = new Button();

            // 2. Приостанавливаем пересчёт layout (оптимизация)
            SuspendLayout();

            // 3. Свойства формы
            Text = "Таксопарк — Диспетчер";          // заголовок окна
            WindowState = FormWindowState.Maximized; // открывать на весь экран
            MinimumSize = new Size(1050, 650);       // минимальный размер

            // 4. Левая панель меню
            pnlMenu.Dock = DockStyle.Left;   // прижать к левому краю
            pnlMenu.Width = 200;             // ширина 200 px
            pnlMenu.BackColor = Styler.Blue; // синий фон из хелпера

            // 5. Логотип
            lblBrand.Text = "TAXI PARK";
            lblBrand.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblBrand.ForeColor = Styler.Yellow;
            lblBrand.Location = new Point(18, 22);
            lblBrand.Size = new Size(170, 45);
            pnlMenu.Controls.Add(lblBrand);

            // 6. Кнопки меню: текст, позиция, Tag (номер раздела), стиль, обработчик
            // btn0 — раздел 0: новый заказ
            btn0.Text = "Новый заказ";
            btn0.Location = new Point(0, 88);
            btn0.Tag = 0;
            Styler.Menu(btn0);
            btn0.Click += Menu_Click;
            pnlMenu.Controls.Add(btn0);

            // btn1 — раздел 1: активные заказы
            btn1.Text = "Активные заказы";
            btn1.Location = new Point(0, 143);
            btn1.Tag = 1;
            Styler.Menu(btn1);
            btn1.Click += Menu_Click;
            pnlMenu.Controls.Add(btn1);

            // btn2 — раздел 2: выпуск на линию (диспетчеризация)
            btn2.Text = "Выпуск на линию";
            btn2.Location = new Point(0, 198);
            btn2.Tag = 2;
            Styler.Menu(btn2);
            btn2.Click += Menu_Click;
            pnlMenu.Controls.Add(btn2);

            // btn3 — раздел 3: график смен
            btn3.Text = "График смен";
            btn3.Location = new Point(0, 253);
            btn3.Tag = 3;
            Styler.Menu(btn3);
            btn3.Click += Menu_Click;
            pnlMenu.Controls.Add(btn3);

            // btn4 — кнопка «Выйти» (обрабатывается в Menu_Click по Text)
            btn4.Text = "Выйти";
            btn4.Location = new Point(0, 308);
            btn4.Tag = 4;
            Styler.Menu(btn4);
            btn4.Click += Menu_Click;
            pnlMenu.Controls.Add(btn4);

            // 7. Правая панель контента
            pnlContent.Dock = DockStyle.Fill;        // занимает всё оставшееся место
            pnlContent.BackColor = Color.WhiteSmoke; // светло-серый фон
            pnlContent.Padding = new Padding(18);    // внутренний отступ

            // 8. Добавляем панели на форму (Fill — первым)
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);

            // 9. Возобновляем перерисовку
            ResumeLayout(false);
        }
    }
}