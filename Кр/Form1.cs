using System;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Кр
{
    public partial class Form1 : Form
    {
        private const string BooksByAuthorQuery = @"
            SELECT l.name AS Library, b.title AS BookTitle, bc.copies AS Copies
            FROM books b
            JOIN authors a ON b.author_id = a.id
            JOIN book_copies bc ON b.id = bc.book_id
            JOIN libraries l ON bc.library_id = l.id
            WHERE a.name = @author";

        private const string RestaurantCountQuery = @"
            SELECT COUNT(*) AS Count
            FROM restaurants
            WHERE district = @district AND category = @category";

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            Text = "SqlTEST";
        }

        /// <summary>
        /// Рядок підключення береться з App.config (connectionStrings → LibraryDb),
        /// а не зашивається в код разом із паролем.
        /// </summary>
        private static string ConnectionString
        {
            get
            {
                var settings = ConfigurationManager.ConnectionStrings["LibraryDb"];
                return settings != null ? settings.ConnectionString : "Server=localhost;Database=library_db;Uid=root;";
            }
        }

        /// <summary>
        /// Виконує SELECT з параметрами. Значення з полів вводу передаються як
        /// параметри, тож лапки в імені автора більше не ламають запит і не
        /// дозволяють SQL-ін'єкцію.
        /// </summary>
        private DataTable ExecuteSelectQuery(string query, params MySqlParameter[] parameters)
        {
            var table = new DataTable();
            try
            {
                using (var connection = new MySqlConnection(ConnectionString))
                using (var command = new MySqlCommand(query, connection))
                using (var adapter = new MySqlDataAdapter(command))
                {
                    command.Parameters.AddRange(parameters);
                    adapter.Fill(table); // сам відкриває і закриває підключення
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(this, ex.Message, "Помилка бази даних", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return table;
        }

        private static bool RequireInput(TextBox box, string fieldName)
        {
            if (!string.IsNullOrWhiteSpace(box.Text)) return true;
            MessageBox.Show("Заповніть поле «" + fieldName + "».", "Потрібні дані",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            box.Focus();
            return false;
        }

        // Пошук книг за автором.
        private void button1_Click(object sender, EventArgs e)
        {
            if (!RequireInput(textBox1, "Автор")) return;

            dataGridView1.DataSource = ExecuteSelectQuery(BooksByAuthorQuery,
                new MySqlParameter("@author", textBox1.Text.Trim()));
        }

        // Кількість ресторанів категорії в районі.
        private void button2_Click(object sender, EventArgs e)
        {
            if (!RequireInput(textBox2, "Район") || !RequireInput(textBox3, "Категорія")) return;

            dataGridView1.DataSource = ExecuteSelectQuery(RestaurantCountQuery,
                new MySqlParameter("@district", textBox2.Text.Trim()),
                new MySqlParameter("@category", textBox3.Text.Trim()));
        }
    }
}
