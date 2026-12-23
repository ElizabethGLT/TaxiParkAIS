using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using TaxiParkAIS.Services;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Admin
{
    public partial class UcAnalytics : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcAnalytics()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка всех данных раздела
        private void LoadData()
        {
            LoadTariffs();
            LoadRevenue();
            LoadExpenses();
        }

        // =====================================================
        // ТАРИФЫ
        // =====================================================

        // Загрузка всех тарифов, включая неактивные
        private void LoadTariffs()
        {
            try
            {
                dgvTariffs.DataSource = null;
                dgvTariffs.Columns.Clear();
                dgvTariffs.AutoGenerateColumns = true;

                dgvTariffs.DataSource = db.QueryProcedure(
                    "dbo.GetManageTariffs"
                );

                // ID нужен для операций, но пользователю его не показываем
                if (dgvTariffs.Columns.Contains("ID"))
                    dgvTariffs.Columns["ID"].Visible = false;

                if (dgvTariffs.Columns.Contains("Активен"))
                {
                    dgvTariffs.Columns["Активен"].HeaderText = "Действует";
                    dgvTariffs.Columns["Активен"].ReadOnly = true;
                }

                UpdateTariffButtons();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки тарифов: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Получение ID выбранного тарифа
        private int GetSelectedTariffId()
        {
            if (dgvTariffs.CurrentRow == null ||
                !dgvTariffs.Columns.Contains("ID") ||
                dgvTariffs.CurrentRow.Cells["ID"].Value == null)
            {
                return 0;
            }

            return Convert.ToInt32(
                dgvTariffs.CurrentRow.Cells["ID"].Value
            );
        }

        // Проверка активности выбранного тарифа
        private bool IsSelectedTariffActive()
        {
            if (dgvTariffs.CurrentRow == null ||
                !dgvTariffs.Columns.Contains("Активен"))
            {
                return false;
            }

            object value =
                dgvTariffs.CurrentRow.Cells["Активен"].Value;

            return value != DBNull.Value &&
                   Convert.ToBoolean(value);
        }

        // Обновление доступности кнопок
        private void UpdateTariffButtons()
        {
            if (btnEditTariff == null)
                return;

            int tariffId = GetSelectedTariffId();
            bool isActive = IsSelectedTariffActive();

            btnEditTariff.Enabled = tariffId > 0;
            btnActivateTariff.Enabled =
                tariffId > 0 && !isActive;

            btnDeactivateTariff.Enabled =
                tariffId > 0 && isActive;
        }

        // Добавление тарифа
        private void btnAddTariff_Click(object sender, EventArgs e)
        {
            string name = UiDialogs.Ask(
                "Добавление тарифа",
                "Введите название тарифа:"
            );

            if (name == null)
                return;

            if (name.Trim() == "")
            {
                MessageBox.Show(
                    "Название тарифа не может быть пустым.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal basePrice;

            if (!AskPrice(
                "Добавление тарифа",
                "Введите базовую стоимость:",
                "100",
                out basePrice))
            {
                return;
            }

            decimal pricePerKm;

            if (!AskPrice(
                "Добавление тарифа",
                "Введите стоимость одного километра:",
                "15",
                out pricePerKm))
            {
                return;
            }

            if (pricePerKm <= 0)
            {
                MessageBox.Show(
                    "Стоимость одного километра должна быть больше нуля.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                db.ExecuteProcedure(
                    "dbo.AddTariff",
                    DatabaseService.P("@Name", name.Trim()),
                    CreateDecimalParameter("@BasePrice", basePrice),
                    CreateDecimalParameter("@PricePerKm", pricePerKm)
                );

                MessageBox.Show(
                    "Тариф успешно добавлен.",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTariffs();
            }
            catch (Exception ex)
            {
                ShowTariffError(ex);
            }
        }

        // Изменение выбранного тарифа
        private void btnEditTariff_Click(object sender, EventArgs e)
        {
            int tariffId = GetSelectedTariffId();

            if (tariffId == 0)
            {
                MessageBox.Show("Сначала выберите тариф.");
                return;
            }

            DataGridViewRow row = dgvTariffs.CurrentRow;

            string currentName =
                Convert.ToString(row.Cells["Название"].Value);

            string currentBasePrice =
                Convert.ToDecimal(
                    row.Cells["Базовая стоимость"].Value
                ).ToString("0.00", CultureInfo.CurrentCulture);

            string currentPricePerKm =
                Convert.ToDecimal(
                    row.Cells["Стоимость за км"].Value
                ).ToString("0.00", CultureInfo.CurrentCulture);

            string name = UiDialogs.Ask(
                "Изменение тарифа",
                "Название тарифа:",
                currentName
            );

            if (name == null)
                return;

            if (name.Trim() == "")
            {
                MessageBox.Show(
                    "Название тарифа не может быть пустым.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            decimal basePrice;

            if (!AskPrice(
                "Изменение тарифа",
                "Базовая стоимость:",
                currentBasePrice,
                out basePrice))
            {
                return;
            }

            decimal pricePerKm;

            if (!AskPrice(
                "Изменение тарифа",
                "Стоимость одного километра:",
                currentPricePerKm,
                out pricePerKm))
            {
                return;
            }

            if (pricePerKm <= 0)
            {
                MessageBox.Show(
                    "Стоимость одного километра должна быть больше нуля.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                db.ExecuteProcedure(
                    "dbo.UpdateTariff",
                    DatabaseService.P("@TariffId", tariffId),
                    DatabaseService.P("@Name", name.Trim()),
                    CreateDecimalParameter("@BasePrice", basePrice),
                    CreateDecimalParameter("@PricePerKm", pricePerKm)
                );

                MessageBox.Show(
                    "Изменения тарифа сохранены.",
                    "Успешно",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadTariffs();
            }
            catch (Exception ex)
            {
                ShowTariffError(ex);
            }
        }

        // Активация тарифа
        private void btnActivateTariff_Click(object sender, EventArgs e)
        {
            ChangeTariffStatus(true);
        }

        // Отключение тарифа
        private void btnDeactivateTariff_Click(object sender, EventArgs e)
        {
            ChangeTariffStatus(false);
        }

        // Общий метод изменения активности тарифа
        private void ChangeTariffStatus(bool isActive)
        {
            int tariffId = GetSelectedTariffId();

            if (tariffId == 0)
            {
                MessageBox.Show("Сначала выберите тариф.");
                return;
            }

            string action = isActive
                ? "активировать"
                : "отключить";

            if (!UiDialogs.Confirm(
                "Вы действительно хотите " + action + " выбранный тариф?"))
            {
                return;
            }

            try
            {
                db.ExecuteProcedure(
                    "dbo.SetTariffActive",
                    DatabaseService.P("@TariffId", tariffId),
                    DatabaseService.P("@IsActive", isActive)
                );

                LoadTariffs();
            }
            catch (Exception ex)
            {
                ShowTariffError(ex);
            }
        }

        // Обновление списка тарифов
        private void btnRefreshTariffs_Click(object sender, EventArgs e)
        {
            LoadTariffs();
        }

        // Ввод и проверка стоимости
        private bool AskPrice(
            string title,
            string prompt,
            string initialValue,
            out decimal value)
        {
            value = 0m;

            string input = UiDialogs.Ask(
                title,
                prompt,
                initialValue
            );

            if (input == null)
                return false;

            bool valid =
                decimal.TryParse(
                    input,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out value
                ) ||
                decimal.TryParse(
                    input,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out value
                );

            if (!valid || value < 0 || value > 99999999.99m)
            {
                MessageBox.Show(
                    "Введите корректную неотрицательную сумму.",
                    "Проверка данных",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            return true;
        }

        // Создание SQL-параметра для денежных значений
        private SqlParameter CreateDecimalParameter(
            string name,
            decimal value)
        {
            SqlParameter parameter =
                new SqlParameter(name, SqlDbType.Decimal);

            parameter.Precision = 10;
            parameter.Scale = 2;
            parameter.Value = value;

            return parameter;
        }

        // Вывод ошибки операции с тарифом
        private void ShowTariffError(Exception ex)
        {
            MessageBox.Show(
                "Не удалось выполнить операцию с тарифом:\n" +
                ex.Message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        // ВЫРУЧКА

        private void LoadRevenue()
        {
            try
            {
                dgvRevenue.Columns.Clear();
                dgvRevenue.AutoGenerateColumns = true;

                dgvRevenue.DataSource = db.QueryProcedure(
                    "dbo.GetMonthlyRevenue"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки данных о выручке: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }


        // РАСХОДЫ

        private void LoadExpenses()
        {
            try
            {
                dgvExpenses.Columns.Clear();
                dgvExpenses.AutoGenerateColumns = true;

                dgvExpenses.DataSource = db.QueryProcedure(
                    "dbo.GetAnalyticsExpenses"
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки расходов: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}