using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using TaxiParkAIS.Services;

namespace TaxiParkAIS.UserControls.Dispatcher
{
    public partial class UcNewOrder : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcNewOrder()
        {
            InitializeComponent();
            LoadLookups(); // загрузить тарифы, водителей, способы оплаты
        }

        // Загрузка справочников в ComboBox'ы
        private void LoadLookups()
        {
            try
            {
                // Загрузка активных тарифов
                DataTable tariffs = db.QueryProcedure("dbo.GetActiveTariffs");

                cmbTariff.DataSource = tariffs;
                cmbTariff.DisplayMember = "Name";
                cmbTariff.ValueMember = "TariffId";
                cmbTariff.SelectedIndex = -1;

                // Загрузка доступных водителей
                DataTable drivers = db.QueryProcedure("dbo.GetAvailableDriversForNewOrder");

                cmbDriver.DataSource = drivers;
                cmbDriver.DisplayMember = "FullName";
                cmbDriver.ValueMember = "EmployeeId";
                cmbDriver.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки тарифов и водителей: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Пересчёт стоимости: BasePrice + km * PricePerKm
        private void Distance_Changed(object s, EventArgs e)
        {
            decimal km;
            string raw = txtDistance.Text.Trim().Replace(',', '.'); // запятая → точка
            if (Decimal.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out km)
                && km >= 0
                && cmbTariff.SelectedItem is DataRowView)
            {
                DataRowView t = (DataRowView)cmbTariff.SelectedItem;
                decimal cost = Convert.ToDecimal(t["BasePrice"]) + km * Convert.ToDecimal(t["PricePerKm"]);
                txtCost.Text = cost.ToString("0.00") + " руб.";
            }
            else
                txtCost.Clear();
        }

        // Создание заказа
        // Создание заказа
        private void Create_Click(object s, EventArgs e)
        {
            try
            {
                decimal km;

                // Проверка заполнения полей
                if (String.IsNullOrWhiteSpace(txtPickup.Text)
                    || String.IsNullOrWhiteSpace(txtDestination.Text)
                    || !Decimal.TryParse(
                        txtDistance.Text.Replace(',', '.'),
                        NumberStyles.Any,
                        CultureInfo.InvariantCulture,
                        out km)
                    || km <= 0
                    || cmbTariff.SelectedValue == null
                    || cmbDriver.SelectedValue == null
                    || String.IsNullOrWhiteSpace(cmbPayment.Text))
                {
                    MessageBox.Show("Заполните адреса, корректное расстояние, тариф, водителя и способ оплаты.");
                    return;
                }

                // Данные клиента
                string clientName = TaxiParkAIS.Helpers.UiDialogs.Ask(
                    "Клиент", "ФИО клиента:");

                if (String.IsNullOrWhiteSpace(clientName))
                    return;

                string phone = TaxiParkAIS.Helpers.UiDialogs.Ask(
                    "Клиент", "Номер телефона клиента:");

                if (String.IsNullOrWhiteSpace(phone))
                    return;

                // Расчёт стоимости для отображения пользователю
                DataRowView tariff = (DataRowView)cmbTariff.SelectedItem;

                decimal cost =
                    Convert.ToDecimal(tariff["BasePrice"])
                    + km * Convert.ToDecimal(tariff["PricePerKm"]);

                // Создание заказа через хранимую процедуру
                db.ExecuteProcedure(
                    "dbo.CreateOrder",
                    DatabaseService.P("@ClientName", clientName.Trim()),
                    DatabaseService.P("@Phone", phone.Trim()),
                    DatabaseService.P("@DriverId", Convert.ToInt32(cmbDriver.SelectedValue)),
                    DatabaseService.P("@TariffId", Convert.ToInt32(cmbTariff.SelectedValue)),
                    DatabaseService.P("@PickupAddress", txtPickup.Text.Trim()),
                    DatabaseService.P("@DestinationAddress", txtDestination.Text.Trim()),
                    DatabaseService.P("@DistanceKm", km),
                    DatabaseService.P("@PaymentMethod", cmbPayment.Text)
                );

                MessageBox.Show(
                    "Заказ успешно сохранён. Стоимость: "
                    + cost.ToString("0.00") + " руб.",
                    "TaxiPark",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Обновляем список водителей и очищаем форму
                LoadLookups();
                Clear_Click(null, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось создать заказ: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Очистка формы
        private void Clear_Click(object s, EventArgs e)
        {
            txtPickup.Clear();
            txtDestination.Clear();
            txtDistance.Clear();
            txtCost.Clear();
            if (cmbTariff.Items.Count > 0) cmbTariff.SelectedIndex = 0;
            if (cmbPayment.Items.Count > 0) cmbPayment.SelectedIndex = 0;
        }
    }
}