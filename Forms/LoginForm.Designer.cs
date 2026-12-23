using System.Drawing;
using System.Windows.Forms;
using TaxiParkAIS.Helpers; // Styler — общие стили

namespace TaxiParkAIS.Forms
{
    // Вторая часть partial-класса LoginForm: визуальные контролы
    partial class LoginForm
    {
        // Поля-контролы
        private Panel pnl;                          // белая «карточка» по центру формы
        private Label lblTitle;                     // заголовок "TAXI PARK"
        private Label lblLogin;                     // подпись «Логин»
        private Label lblPassword;                  // подпись «Пароль»
        private Label lblError;                     // строка ошибки (красный текст)
        private TextBox txtLogin;                   // поле ввода логина
        private TextBox txtPassword;                // поле ввода пароля
        private Button btnLogin;                    // кнопка «Войти»

        // Создаёт контролы, настраивает свойства, добавляет на форму
        private void InitializeComponent()
        {
            // 1. Создание экземпляров
            pnl = new Panel();
            lblTitle = new Label();
            lblLogin = new Label();
            lblPassword = new Label();
            lblError = new Label();
            txtLogin = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();

            // 2. Пауза перерисовки
            SuspendLayout();

            // 3. Свойства самой формы
            Text = "Taxi Park — вход";                         // заголовок окна
            StartPosition = FormStartPosition.CenterScreen;    // по центру экрана
            ClientSize = new Size(520, 430);                   // размер клиентской области
            BackColor = Color.FromArgb(242, 245, 248);         // светло-серо-голубой фон
            FormBorderStyle = FormBorderStyle.FixedSingle;     // фиксированная рамка (нельзя тянуть)
            MaximizeBox = false;                               // убрать кнопку «развернуть»

            // 4. Белая карточка по центру
            pnl.Size = new Size(390, 340);
            pnl.Location = new Point(65, 45);                  
            pnl.BackColor = Color.White;

            // 5. Заголовок
            lblTitle.Text = "TAXI PARK";
            lblTitle.Font = new Font("Segoe UI", 23, FontStyle.Bold);
            lblTitle.ForeColor = Styler.Blue;
            lblTitle.Location = new Point(103, 22);
            lblTitle.AutoSize = true;                          // размер подстраивается под текст

            // 6. Поле логина
            lblLogin.Text = "Логин";
            lblLogin.Location = new Point(40, 100);
            lblLogin.AutoSize = true;
            txtLogin.Location = new Point(40, 124);
            txtLogin.Size = new Size(310, 30);
            Styler.Text(txtLogin);                             // единый стиль текстового поля

            // 7. Поле пароля
            lblPassword.Text = "Пароль";
            lblPassword.Location = new Point(40, 170);
            lblPassword.AutoSize = true;
            txtPassword.Location = new Point(40, 194);
            txtPassword.Size = new Size(310, 30);
            txtPassword.UseSystemPasswordChar = true;          // символы скрываются точками
            Styler.Text(txtPassword);

            // 8. Кнопка «Войти»
            btnLogin.Text = "Войти";
            btnLogin.Location = new Point(40, 245);
            btnLogin.Size = new Size(310, 42);
            Styler.Button(btnLogin);                           // единый стиль кнопки
            btnLogin.Click += btnLogin_Click;                  // обработчик из LoginForm.cs

            // 9. Строка ошибки
            lblError.Location = new Point(25, 295);
            lblError.Size = new Size(340, 35);
            lblError.ForeColor = Color.Firebrick;              // тёмно-красный
            lblError.TextAlign = ContentAlignment.MiddleCenter;

            // 10. Добавляем всё в карточку, карточку — на форму
            pnl.Controls.AddRange(new Control[]
            {
                lblTitle, lblLogin, txtLogin, lblPassword, txtPassword, btnLogin, lblError
            });
            Controls.Add(pnl);

            // 11. Возобновляем перерисовку
            ResumeLayout(false);
        }
    }
}