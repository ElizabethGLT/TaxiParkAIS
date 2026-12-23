
using System;
using System.Data;
using System.Windows.Forms;
using TaxiParkAIS.Services;

namespace TaxiParkAIS.UserControls.Driver
{
    public partial class UcDriverOrders : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcDriverOrders()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка заказов текущего водителя
        private void LoadData()
        {
            try
            {
                dgvData.Columns.Clear();
                dgvData.AutoGenerateColumns = true;

                int driver = AppSession.CurrentUser.Id;

                dgvData.DataSource = db.QueryProcedure(
                    "dbo.GetDriverOrders",
                    DatabaseService.P("@DriverId", driver)
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка загрузки заказов: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Получение ID выбранного заказа
        private int SelectedId()
        {
            if (dgvData.CurrentRow == null)
                return 0;

            return Convert.ToInt32(
                dgvData.CurrentRow.Cells["Номер"].Value);
        }

        // Обработка кнопок
        private void Action_Click(object sender, EventArgs e)
        {
            try
            {
                // Позвонить диспетчеру
                if (sender == btn2)
                {
                    DataTable result = db.QueryProcedure(
                        "dbo.GetActiveDispatcherPhone");

                    if (result.Rows.Count == 0
                        || result.Rows[0]["Phone"] == DBNull.Value
                        || String.IsNullOrWhiteSpace(
                            Convert.ToString(result.Rows[0]["Phone"])))
                    {
                        MessageBox.Show("Телефон диспетчера не указан.");
                    }
                    else
                    {
                        MessageBox.Show(
                            "Телефон диспетчера: "
                            + result.Rows[0]["Phone"]);
                    }

                    return;
                }

                int id = SelectedId();

                if (id == 0)
                {
                    MessageBox.Show("Выберите заказ.");
                    return;
                }

                int driver = AppSession.CurrentUser.Id;

                if (sender == btn0)
                {
                    // Принять заказ
                    AcceptOrder(id, driver);
                }
                else if (sender == btn1)
                {
                    // Завершить заказ
                    CompleteOrder(id, driver);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ошибка обработки заказа: " + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // Принятие заказа
        private void AcceptOrder(int id, int driver)
        {
            db.ExecuteProcedure(
                "dbo.AcceptOrder",
                DatabaseService.P("@OrderId", id),
                DatabaseService.P("@DriverId", driver)
            );

            MessageBox.Show(
                "Заказ принят. Статус изменён на «Выполняется».");
        }

        // Завершение заказа и создание платежа
        private void CompleteOrder(int id, int driver)
        {
            db.ExecuteProcedure(
                "dbo.CompleteOrder",
                DatabaseService.P("@OrderId", id),
                DatabaseService.P("@DriverId", driver)
            );

            MessageBox.Show(
                "Поездка завершена. Информация о платеже сохранена.");
        }
    }
}
