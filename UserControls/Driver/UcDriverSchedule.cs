
using System;
using System.Data;
using System.Windows.Forms;
using TaxiParkAIS.Services;

namespace TaxiParkAIS.UserControls.Driver
{
    public partial class UcDriverSchedule : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcDriverSchedule()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка смен и зарплаты водителя
        private void LoadData()
        {
            try
            {
                int driver = AppSession.CurrentUser == null
                    ? -1
                    : AppSession.CurrentUser.Id;

                // Загрузка смен
                dgvData.Columns.Clear();
                dgvData.AutoGenerateColumns = true;

                dgvData.DataSource = db.QueryProcedure(
                    "dbo.GetDriverShifts",
                    DatabaseService.P("@DriverId", driver)
                );

                // Расчёт зарплаты за текущий месяц
                DataTable salaryData = db.QueryProcedure(
                    "dbo.GetDriverMonthlySalary",
                    DatabaseService.P("@DriverId", driver)
                );

                decimal salary = 0;

                if (salaryData.Rows.Count > 0
                    && salaryData.Rows[0]["Salary"] != DBNull.Value)
                {
                    salary = Convert.ToDecimal(
                        salaryData.Rows[0]["Salary"]);
                }

                txtSalary.Text = salary.ToString("N2") + " руб.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки смен и зарплаты: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Оба обработчика кнопок используют общий метод
        private void EndShift_Click(object sender, EventArgs e)
        {
            CompleteSelectedShift();
        }

        private void btnEndShift_Click(object sender, EventArgs e)
        {
            CompleteSelectedShift();
        }

        // Завершение выбранной смены
        private void CompleteSelectedShift()
        {
            try
            {
                if (AppSession.CurrentUser == null)
                {
                    MessageBox.Show("Пользователь не авторизован.");
                    return;
                }

                if (dgvData.CurrentRow == null)
                {
                    MessageBox.Show("Выберите смену.");
                    return;
                }

                int shiftId = Convert.ToInt32(
                    dgvData.CurrentRow.Cells["ShiftId"].Value);

                int driver = AppSession.CurrentUser.Id;

                // Завершение смены через хранимую процедуру
                db.ExecuteProcedure(
                    "dbo.CompleteShift",
                    DatabaseService.P("@ShiftId", shiftId),
                    DatabaseService.P("@DriverId", driver)
                );

                MessageBox.Show(
                    "Смена завершена! Автомобиль возвращён в резерв.",
                    "TaxiPark",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось завершить смену: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
