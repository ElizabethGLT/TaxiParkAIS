using System;
using System.Data;
using System.Data.SqlClient;   // ADO.NET для SQL Server
using System.Configuration;    // ConfigurationManager — чтение строки подключения из App.config
using System.Security.Cryptography; // SHA256
using System.Text;

namespace TaxiParkAIS.Services
{
    // Модель пользователя (не таблица, а C#-объект)
    public sealed class EmployeeInfo
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public string Login { get; set; }
    }

    // Глобальная сессия: кто сейчас работает
    public static class AppSession
    {
        public static EmployeeInfo CurrentUser { get; set; }
    }

    // Сервис работы с БД
    public class DatabaseService
    {
        // Строка подключения: из App.config 
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings settings = ConfigurationManager.ConnectionStrings["TaxiPark"];
                return settings == null
                    ? @"Data Source=localhost;Initial Catalog=TaxiPark;Integrated Security=True;Connect Timeout=10;"
                    : settings.ConnectionString;
            }
        }

        // Создаёт новое соединение (не открывает)
        public SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        // Проверка доступности БД
        public bool TestConnection(out string message)
        {
            try
            {
                using (var c = CreateConnection()) c.Open();
                message = "Подключение к TaxiPark успешно.";
                return true;
            }
            catch (Exception ex)
            {
                message = "Не удалось подключиться к базе TaxiPark...\n\n" + ex.Message;
                return false;
            }
        }

        // SELECT → DataTable (для таблиц)
        public DataTable Query(string sql, params SqlParameter[] parameters)
        {
            var table = new DataTable();
            using (var c = CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                adapter.Fill(table);
            }
            return table;
        }

        // INSERT/UPDATE/DELETE → число затронутых строк
        public int Execute(string sql, params SqlParameter[] parameters)
        {
            using (var c = CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                c.Open();
                return cmd.ExecuteNonQuery();
            }
        }
        // Вызов хранимой процедуры без возвращаемой таблицы
        public int ExecuteProcedure(string procedureName, params SqlParameter[] parameters)
        {
            using (var c = CreateConnection())
            using (var cmd = new SqlCommand(procedureName, c))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                c.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Вызов хранимой процедуры с возвращением DataTable
        public DataTable QueryProcedure(string procedureName, params SqlParameter[] parameters)
        {
            var table = new DataTable();

            using (var c = CreateConnection())
            using (var cmd = new SqlCommand(procedureName, c))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;

                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                adapter.Fill(table);
            }

            return table;
        }
        // Запрос одного значения (COUNT, MAX, ID и т.п.)
        public object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (var c = CreateConnection())
            using (var cmd = new SqlCommand(sql, c))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                c.Open();
                return cmd.ExecuteScalar();
            }
        }

        // Утилита: создать SqlParameter, null → DBNull
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        // SHA-256 хеш пароля в HEX (верхний регистр)
        public static string HashPassword(string password)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password ?? ""));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("X2"));
                return sb.ToString();
            }
        }

        // Проверка логина/пароля
        public EmployeeInfo Authenticate(string login, string password)
        {
            DataTable t = Query(
                "SELECT EmployeeId,FullName,Role,Login,PasswordHash FROM dbo.Employees WHERE Login=@login AND IsActive=1",
                P("@login", login));

            if (t.Rows.Count == 0) return null; // нет такого логина или отключён

            DataRow r = t.Rows[0];

            // Сравниваем хеши (без учёта регистра)
            if (!String.Equals(Convert.ToString(r["PasswordHash"]), HashPassword(password), StringComparison.OrdinalIgnoreCase))
                return null;

            return new EmployeeInfo
            {
                Id = Convert.ToInt32(r["EmployeeId"]),
                FullName = Convert.ToString(r["FullName"]),
                Role = Convert.ToString(r["Role"]),
                Login = Convert.ToString(r["Login"])
            };
        }
    }
}