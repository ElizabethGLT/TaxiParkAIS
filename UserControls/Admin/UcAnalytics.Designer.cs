using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Admin
{
    partial class UcAnalytics
    {
        // Заголовок раздела
        private Label lblTitle;

        // Основные вкладки
        private TabControl tabs;

        private TabPage tpTariffs;
        private TabPage tpRevenue;
        private TabPage tpExpenses;

        // Таблицы
        private DataGridView dgvTariffs;
        private DataGridView dgvRevenue;
        private DataGridView dgvExpenses;

        // Панель кнопок управления тарифами
        private FlowLayoutPanel pnlTariffButtons;

        // Кнопки управления тарифами
        private Button btnAddTariff;
        private Button btnEditTariff;
        private Button btnActivateTariff;
        private Button btnDeactivateTariff;
        private Button btnRefreshTariffs;

        private void InitializeComponent()
        {
            lblTitle = new Label();

            tabs = new TabControl();

            tpTariffs = new TabPage("Тарифы");
            tpRevenue = new TabPage("Выручка");
            tpExpenses = new TabPage("Расходы");

            dgvTariffs = new DataGridView();
            dgvRevenue = new DataGridView();
            dgvExpenses = new DataGridView();

            pnlTariffButtons = new FlowLayoutPanel();

            btnAddTariff = new Button();
            btnEditTariff = new Button();
            btnActivateTariff = new Button();
            btnDeactivateTariff = new Button();
            btnRefreshTariffs = new Button();

            SuspendLayout();

            // Основной UserControl
            BackColor = Color.WhiteSmoke;
            Dock = DockStyle.Fill;
            Padding = new Padding(18);

            // Заголовок
            lblTitle = Styler.Title("Тарифы и аналитика");
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 55;
            lblTitle.Margin = new Padding(0);

            // Основные вкладки
            tabs.Dock = DockStyle.Fill;
            tabs.Margin = new Padding(0);

            // -----------------------------------------
            // ВКЛАДКА «ТАРИФЫ»
            // -----------------------------------------

            dgvTariffs.Dock = DockStyle.Fill;
            dgvTariffs.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvTariffs.ScrollBars = ScrollBars.Both;
            dgvTariffs.AllowUserToAddRows = false;

            Styler.Grid(dgvTariffs);

            dgvTariffs.SelectionChanged +=
                (sender, e) => UpdateTariffButtons();

            // Панель кнопок
            pnlTariffButtons.Dock = DockStyle.Bottom;
            pnlTariffButtons.Height = 105;
            pnlTariffButtons.Padding = new Padding(8);
            pnlTariffButtons.FlowDirection =
                FlowDirection.LeftToRight;
            pnlTariffButtons.WrapContents = true;
            pnlTariffButtons.AutoScroll = true;
            pnlTariffButtons.BackColor = Color.WhiteSmoke;

            // Добавление
            btnAddTariff.Text = "Добавить";
            Styler.Button(btnAddTariff);
            btnAddTariff.Size = new Size(135, 38);
            btnAddTariff.Click += btnAddTariff_Click;

            // Изменение
            btnEditTariff.Text = "Изменить";
            Styler.Button(btnEditTariff);
            btnEditTariff.Size = new Size(135, 38);
            btnEditTariff.Click += btnEditTariff_Click;

            // Активация
            btnActivateTariff.Text = "Активировать";
            Styler.Button(btnActivateTariff);
            btnActivateTariff.Size = new Size(135, 38);
            btnActivateTariff.Click += btnActivateTariff_Click;

            // Отключение
            btnDeactivateTariff.Text = "Отключить";
            Styler.Button(btnDeactivateTariff);
            btnDeactivateTariff.Size = new Size(135, 38);
            btnDeactivateTariff.Click += btnDeactivateTariff_Click;

            // Обновление
            btnRefreshTariffs.Text = "Обновить";
            Styler.Button(btnRefreshTariffs);
            btnRefreshTariffSize();

            btnRefreshTariffs.Click += btnRefreshTariffs_Click;

            // Начальное состояние кнопок
            btnEditTariff.Enabled = false;
            btnActivateTariff.Enabled = false;
            btnDeactivateTariff.Enabled = false;

            // Добавление кнопок на панель
            pnlTariffButtons.Controls.Add(btnAddTariff);
            pnlTariffButtons.Controls.Add(btnEditTariff);
            pnlTariffButtons.Controls.Add(btnActivateTariff);
            pnlTariffButtons.Controls.Add(btnDeactivateTariff);
            pnlTariffButtons.Controls.Add(btnRefreshTariffs);

            // Таблица и панель кнопок
            tpTariffs.Controls.Add(dgvTariffs);
            tpTariffs.Controls.Add(pnlTariffButtons);

            // -----------------------------------------
            // ВКЛАДКА «ВЫРУЧКА»
            // -----------------------------------------

            dgvRevenue.Dock = DockStyle.Fill;
            dgvRevenue.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvRevenue.ScrollBars = ScrollBars.Both;

            Styler.Grid(dgvRevenue);

            tpRevenue.Controls.Add(dgvRevenue);

            // -----------------------------------------
            // ВКЛАДКА «РАСХОДЫ»
            // -----------------------------------------

            dgvExpenses.Dock = DockStyle.Fill;
            dgvExpenses.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.ScrollBars = ScrollBars.Both;

            Styler.Grid(dgvExpenses);

            tpExpenses.Controls.Add(dgvExpenses);

            // Добавление вкладок
            tabs.TabPages.Add(tpTariffs);
            tabs.TabPages.Add(tpRevenue);
            tabs.TabPages.Add(tpExpenses);

            // Добавление элементов на UserControl
            Controls.Add(tabs);
            Controls.Add(lblTitle);

            ResumeLayout(false);
        }

        // Размер кнопки обновления
        private void btnRefreshTariffSize()
        {
            btnRefreshTariffs.Size = new Size(135, 38);
        }
    }
}