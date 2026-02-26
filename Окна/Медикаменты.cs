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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Справочник_лекаря.Окна
{
    public partial class Медикаменты: Form
    {
        private SqlConnection SQLconnection;

        SqlDataAdapter adapter;
        DataTable table;
        BindingSource bs;

        public Медикаменты()
        {
            InitializeComponent();
        }

        private void Медикаменты_Load(object sender, EventArgs e)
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
                MessageBox.Show("Не удалось загрузить данные медикаментов");
            }
        }

        private void LoadData()
        {
            adapter = new SqlDataAdapter(
                "SELECT [Id], [Лекарства], [Взаимозаменяемые] FROM Medic_Table",
                SQLconnection);

            SqlCommandBuilder builder = new SqlCommandBuilder(adapter);

            table = new DataTable();
            adapter.Fill(table);

            bs = new BindingSource();
            bs.DataSource = table;

            dataGridView1.DataSource = bs;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = false;
            dataGridView1.AllowUserToAddRows = true;
        }

        //добавить 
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

        //удалить
        private void button3_Click(object sender, EventArgs e)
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
                MessageBox.Show(ex.Message, "Ошибка удаления строки. Медикаменты.cs", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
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
