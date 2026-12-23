using System.Drawing;
using System.Windows.Forms;

namespace TaxiParkAIS.Helpers
{
    // Статический класс-хелпер для единообразного оформления контролов
    // static class — нельзя создать экземпляр, только вызывать методы/поля через имя класса
    public static class Styler
    {
        // Цветовая палитра (readonly — нельзя переприсвоить после инициализации)
        public static readonly Color Yellow = Color.FromArgb(255, 196, 0), 
            Blue = Color.SteelBlue, 
            Ink = Color.FromArgb(42, 52, 62);   

        // Стиль обычной кнопки (жёлтая заливка, тёмный текст, без рамки)
        public static void Button(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;                  // плоский вид
            b.FlatAppearance.BorderSize = 0;               // убрать рамку
            b.BackColor = Yellow;                          // жёлтый фон
            b.ForeColor = Ink;                             // тёмный текст
            b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            b.Cursor = Cursors.Hand;                       // курсор-рука (как у ссылки)
        }

        // Стиль кнопки бокового меню (синяя, белый текст, выравнивание влево)
        public static void Menu(Button b)
        {
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 115, 155); // подсветка при наведении
            b.BackColor = Blue;                            // синий фон
            b.ForeColor = Color.White;                     // белый текст
            b.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            b.TextAlign = ContentAlignment.MiddleLeft;     // текст слева
            b.Padding = new Padding(18, 0, 0, 0);          // отступ слева 18 px
            b.Size = new Size(200, 50);                    // фиксированный размер
        }

        // Стиль текстового поля
        public static void Text(TextBox t)
        {
            t.Font = new Font("Segoe UI", 10F);
            t.BorderStyle = BorderStyle.FixedSingle;       // обычная однолинейная рамка
        }

        // Стиль выпадающего списка
        public static void Combo(ComboBox c)
        {
            c.Font = new Font("Segoe UI", 10F);
            c.DropDownStyle = ComboBoxStyle.DropDownList;  // только выбор из списка, без ручного ввода
        }

        // Стиль таблицы (DataGridView)
        public static void Grid(DataGridView g)
        {
            g.BackgroundColor = Color.White;               // белый фон
            g.BorderStyle = BorderStyle.None;              // без внешней рамки
            g.AllowUserToAddRows = false;                  // убрать пустую строку для добавления
            g.ReadOnly = true;                             // только чтение (данные меняются через формы)
            g.MultiSelect = false;                         // нельзя выделять несколько строк
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect; // выделяется вся строка
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // колонки на всю ширину
            g.RowHeadersVisible = false;                   // скрыть левый столбец с заголовками строк
            g.EnableHeadersVisualStyles = false;           // отключить системный стиль заголовков
            g.ColumnHeadersDefaultCellStyle.BackColor = Blue;          // синий фон заголовков
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;   // белый текст
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 249, 250); // «зебра» строк
            g.RowTemplate.Height = 30;                     // высота строки 30 px
        }

        // Фабричный метод: создаёт и возвращает готовый заголовок (Label)
        // Возвращает Label — вызывающий сам добавляет его в Controls
        public static Label Title(string s)
        {
            return new Label
            {
                Text = s,
                AutoSize = true,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold),
                ForeColor = Ink,
                Location = new Point(24, 20)
            };
        }
    }
}