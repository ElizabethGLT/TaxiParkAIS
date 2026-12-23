
using System;
using System.Data;
using System.Windows.Forms;
using TaxiParkAIS.Services;

namespace TaxiParkAIS.UserControls.Driver
{
    public partial class UcRepairRequest : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcRepairRequest()
        {
            InitializeComponent();
            LoadCars();
        }

        // Загрузка автомобиля из активной смены водителя
        private void LoadCars()
        {
            try
            {
                cmbCar.DataSource = null;
                cmbCar.Items.Clear();

                cmbCar.Enabled = false;

                if (AppSession.CurrentUser == null)
                    return;

                int driver = AppSession.CurrentUser.Id;

                DataTable cars = db.QueryProcedure(
                    "dbo.GetDriverActiveShiftCar",
                    DatabaseService.P("@DriverId", driver)
                );

                cmbCar.DataSource = cars;
                cmbCar.DisplayMember = "CarTitle";
                cmbCar.ValueMember = "CarId";

                // Автомобиль выбирается автоматически
                cmbCar.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки автомобиля: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Отправка заявки на ремонт
        private void Send_Click(object s, EventArgs e)
        {
            try
            {
                if (String.IsNullOrWhiteSpace(txtDescription.Text))
                {
                    MessageBox.Show("Опишите неисправность.");
                    return;
                }

                if (AppSession.CurrentUser == null)
                {
                    MessageBox.Show("Пользователь не авторизован.");
                    return;
                }

                int driver = AppSession.CurrentUser.Id;

                if (cmbCar.SelectedValue == null)
                {
                    MessageBox.Show(
                        "У вас нет активной смены на линии. " +
                        "Отправить заявку на ремонт сейчас нельзя.");
                    LoadCars();
                    return;
                }

                // Создание заявки через хранимую процедуру.
                // Автомобиль повторно определяется внутри БД.
                db.ExecuteProcedure(
                    "dbo.CreateRepairRequest",
                    DatabaseService.P("@DriverId", driver),
                    DatabaseService.P(
                        "@Description",
                        txtDescription.Text.Trim())
                );

                MessageBox.Show(
                    "Заявка на ремонт успешно отправлена.",
                    "TaxiPark",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                txtDescription.Clear();

                LoadCars();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось отправить заявку: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                LoadCars();
            }
        }
    }
}
