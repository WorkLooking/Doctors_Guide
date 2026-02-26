using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Справочник_лекаря.Окна
{
    public partial class Склад: Form
    {
        private SqlConnection SQLconnection;

        SqlDataAdapter adapter;
        DataTable table;
        BindingSource bs;

        public Склад()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        //  Загрузка формы
        private void Склад_Load(object sender, EventArgs e)
        {
            try
            {
                SQLconnection = new SqlConnection(
                    ConfigurationManager.ConnectionStrings["BaseLink"].ConnectionString);
                SQLconnection.Open();

                LoadData();
            }
            catch
            {
                MessageBox.Show("Не удалось загрузить данные склада");
            }
        }

        //  Метод загрузки данных
        private void LoadData()
        {
            adapter = new SqlDataAdapter(
                "SELECT [Id], [Лекарства], [Количество], [Статус] FROM Medic_Table",
                SQLconnection);

            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            table = new DataTable();
            adapter.Fill(table);

            bs = new BindingSource();
            bs.DataSource = table;

            dataGridView1.DataSource = bs;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = false;
            //dataGridView1.Columns["Статус"].ReadOnly = true;
            dataGridView1.AllowUserToAddRows = true;
        }

        //  Кнопка "Сохранить"
        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView1.EndEdit();
                bs.EndEdit();
                adapter.Update(table); // ВСЕ изменения в БД

                MessageBox.Show("Изменения сохранены");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка сохранения");
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }


        // количество - списанное
        private void button3_Click(object sender, EventArgs e)
        {

            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку в таблице");
                return;
            }

            if (!int.TryParse(textBox2.Text, out int subValue) || subValue <= 0)
            {
                MessageBox.Show("Введите корректное число для списания");
                return;
            }

            var row = dataGridView1.CurrentRow;
            int currentAmount = Convert.ToInt32(row.Cells["Количество"].Value);

            if (currentAmount < subValue)
            {
                MessageBox.Show("Недостаточно на складе");
                return;
            }

            row.Cells["Количество"].Value = currentAmount - subValue;

            UpdateStatus(row);  
            textBox1.Clear();
        }

        private void UpdateStatus(DataGridViewRow row)
        {
            int amount = Convert.ToInt32(row.Cells["Количество"].Value);

            row.Cells["Статус"].Value = amount > 0
                ? "В наличии"
                : "Нет в наличии";
        }

        // количество + пополнение
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите строку в таблице");
                return;
            }

            if (!int.TryParse(textBox1.Text, out int addValue) || addValue <= 0)
            {
                MessageBox.Show("Введите корректное число для пополнения");
                return;
            }

            var row = dataGridView1.CurrentRow;
            int currentAmount = Convert.ToInt32(row.Cells["Количество"].Value);

            row.Cells["Количество"].Value = currentAmount + addValue;

            UpdateStatus(row);  
            textBox1.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                int index = dataGridView1.CurrentCell.RowIndex;
                int idToDelete = Convert.ToInt32(dataGridView1.Rows[index].Cells["Id"].Value);

                using (SqlCommand command = new SqlCommand("DELETE FROM Medic_Table WHERE Id = @Id", SQLconnection))
                {
                    command.Parameters.AddWithValue("@Id", idToDelete);
                    command.ExecuteNonQuery();
                }

                dataGridView1.Rows.RemoveAt(index);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка удаления строки. Болезни.cs", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                LoadData(); // просто перезагружаем данные
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка обновления");
            }
        }
    }
}
