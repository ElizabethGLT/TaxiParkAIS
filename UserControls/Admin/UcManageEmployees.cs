
using System;
using System.Windows.Forms;
using TaxiParkAIS.Services;
using TaxiParkAIS.Helpers;

namespace TaxiParkAIS.UserControls.Admin
{
    public partial class UcManageEmployees : UserControl
    {
        private readonly DatabaseService db = new DatabaseService();

        public UcManageEmployees()
        {
            InitializeComponent();
            LoadData();
        }

        // Загрузка всех сотрудников, включая отключённых
        private void LoadData()
        {
            dgvData.Columns.Clear();
            dgvData.AutoGenerateColumns = true;

            dgvData.DataSource = db.QueryProcedure(
                "dbo.GetManageEmployees");
        }

        // ID выбранного сотрудника
        private int SelectedId()
        {
            return dgvData.CurrentRow == null
                ? 0
                : Convert.ToInt32(
                    dgvData.CurrentRow.Cells["ID"].Value);
        }

        private void Action_Click(object sender, EventArgs e)
        {
            try
            {
                Button b = sender as Button;

                if (b == btn0)
                {
                    AddEmployee();
                }
                else if (b == btn1)
                {
                    DeactivateEmployee();
                }
                else if (b == btn2)
                {
                    ChangeRole();
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Не удалось выполнить операцию с сотрудником: " +
                    ex.Message);
            }
        }

        // Добавление сотрудника
        private void AddEmployee()
        {
            string name = UiDialogs.Ask(
                "Новый сотрудник",
                "ФИО сотрудника:");

            if (String.IsNullOrWhiteSpace(name))
                return;

            string login = UiDialogs.Ask(
                "Новый сотрудник",
                "Логин:");

            if (String.IsNullOrWhiteSpace(login))
                return;

            string pass = UiDialogs.Ask(
                "Новый сотрудник",
                "Пароль:");

            if (String.IsNullOrWhiteSpace(pass))
                return;

            string role = UiDialogs.Ask(
                "Роль",
                "Введите: Водитель, Диспетчер или Администратор:",
                "Водитель");

            if (role != "Водитель" &&
                role != "Диспетчер" &&
                role != "Администратор")
            {
                MessageBox.Show("Указана неизвестная роль.");
                return;
            }

            string phone = UiDialogs.Ask(
                "Новый сотрудник",
                "Телефон:");

            // Хешируем пароль до передачи в SQL
            string passwordHash =
                DatabaseService.HashPassword(pass);

            db.ExecuteProcedure(
                "dbo.AddEmployee",
                DatabaseService.P("@FullName", name.Trim()),
                DatabaseService.P("@Login", login.Trim()),
                DatabaseService.P("@PasswordHash", passwordHash),
                DatabaseService.P("@Role", role),
                DatabaseService.P(
                    "@Phone",
                    String.IsNullOrWhiteSpace(phone)
                        ? null
                        : phone.Trim()));

            MessageBox.Show("Сотрудник успешно добавлен.");
        }

        // Отключение учётной записи
        private void DeactivateEmployee()
        {
            int id = SelectedId();

            if (id == 0)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            if (!UiDialogs.Confirm(
                "Отключить выбранную учётную запись?"))
                return;

            db.ExecuteProcedure(
                "dbo.DeactivateEmployee",
                DatabaseService.P("@EmployeeId", id));

            MessageBox.Show(
                "Учётная запись сотрудника отключена.");
        }

        // Изменение роли сотрудника
        private void ChangeRole()
        {
            int id = SelectedId();

            if (id == 0)
            {
                MessageBox.Show("Выберите сотрудника.");
                return;
            }

            string role = UiDialogs.Ask(
                "Изменение роли",
                "Новая роль: Водитель, Диспетчер или Администратор:",
                "Водитель");

            if (String.IsNullOrWhiteSpace(role))
                return;

            if (role != "Водитель" &&
                role != "Диспетчер" &&
                role != "Администратор")
            {
                MessageBox.Show("Указана неизвестная роль.");
                return;
            }

            db.ExecuteProcedure(
                "dbo.ChangeEmployeeRole",
                DatabaseService.P("@EmployeeId", id),
                DatabaseService.P("@Role", role));

            MessageBox.Show("Роль сотрудника успешно изменена.");
        }
    }
}
