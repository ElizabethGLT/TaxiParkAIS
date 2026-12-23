using System;
using System.Windows.Forms;
using TaxiParkAIS.Services; // DatabaseService (работа с БД), AppSession, EmployeeInfo

namespace TaxiParkAIS.Forms
{
    // Форма входа. Наследуется от BaseForm
    public partial class LoginForm : BaseForm
    {
        // Слой доступа к БД. readonly — ссылку нельзя переприсвоить после создания
        private readonly DatabaseService db = new DatabaseService();

        public LoginForm()
        {
            InitializeComponent(); // создаёт txtLogin, txtPassword, btnLogin, lblError (в Designer.cs)
        }

        // Обработчик кнопки «Войти»
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Валидация: логин и пароль не должны быть пустыми/пробельными
            if (String.IsNullOrWhiteSpace(txtLogin.Text) || String.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "Введите логин и пароль.";
                return;
            }

            try
            {
                // 2. Проверка учётных данных в БД (внутри — хеширование пароля и сравнение)
                EmployeeInfo user = db.Authenticate(txtLogin.Text.Trim(), txtPassword.Text);

                // 3. Если пользователь не найден или отключён — сообщаем об ошибке
                if (user == null)
                {
                    lblError.Text = "Неверный логин или пароль либо учетная запись отключена.";
                    return;
                }

                // 4. Запоминаем пользователя в глобальной сессии
                AppSession.CurrentUser = user;

                // 5. Выбираем форму по роли
                Form next;
                if (user.Role == "Администратор") next = new AdminForm();
                else if (user.Role == "Диспетчер") next = new DispatcherForm();
                else next = new DriverForm(); // по умолчанию — водитель

                // 6. Скрываем форму логина и показываем рабочую форму
                Hide();

                // 7. Когда рабочая форма закроется — закрываем и форму логина (завершаем приложение)
                next.FormClosed += (s, a) => Close();

                next.Show();
            }
            catch (Exception ex)
            {
                // 8. Любая ошибка (нет БД, нет соединения, неверная схема) — показываем сообщение
                MessageBox.Show(
                    "Ошибка доступа к базе данных. Сначала выполните Database/Create_TaxiPark.sql.\n\n" + ex.Message,
                    "TaxiPark",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}