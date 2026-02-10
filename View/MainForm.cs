using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using RR8Shumeyko.DBContext;
using RR8Shumeyko.View;

namespace RR8Shumeyko
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void buttonShowJuri_Click(object sender, EventArgs e)
        {
            JuriList = new List<int>();
            JuriList = JsonSerializer.Deserialize<List<int>>
            (dataGridViewActivitiy.CurrentRow.Cells[6].Value.ToString());
            FormShowJuri  form  = new FormShowJuri();
            form.ShowDialog();

        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            FormAddActivity addActivity = new FormAddActivity();    
            addActivity.ShowDialog();
            activityBindingSource.DataSource = DBConst.Model1.Activity.ToList();
        }
        public static List<int> JuriList;

        private void MainForm_Load(object sender, EventArgs e)
        {
            activityBindingSource.DataSource = DBConst.Model1.Activity.ToList();
        }
    }
}
