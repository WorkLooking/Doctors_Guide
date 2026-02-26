using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Справочник_лекаря.Окна;

namespace Справочник_лекаря
{
    public partial class Меню: Form
    {
        public Меню()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void База_Load(object sender, EventArgs e)
        {

        }


        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ButtonIllness(object sender, EventArgs e)
        {
            Болезни form = new Болезни();
            form.Show();
        }

        private void ButtonWarehouse(object sender, EventArgs e)
        {
            Склад form = new Склад();
            form.Show();
        }

        private void ButtonMedicines(object sender, EventArgs e)
        {
            Медикаменты form = new Медикаменты();
            form.Show();
        }

        private void ButtonCheckup(object sender, EventArgs e)
        {
            Осмотр_пациента form = new Осмотр_пациента();
            form.Show();
        }
    }
}
