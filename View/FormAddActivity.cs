using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RR8Shumeyko.DBContext;
using System.Text.Json;

namespace RR8Shumeyko.View
{
    public partial class FormAddActivity : Form
    {
        public FormAddActivity()
        {
            InitializeComponent();
        }
      
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void buttonAddActive_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(textBoxTittle.Text))
            {
                MessageBox.Show("Заполните поле Название!");
                return;
            }
            try
            {
                Convert.ToInt32(textBoxDay.Text);
            }
            catch (Exception)
            {
                MessageBox.Show("В поле день должно стоять целочисленное значение!");
                return;

            }
            if (Id_Juri.Count <= 0)
            {
                MessageBox.Show("Добавте хотябы одного члена жюри!");
                return;
            }
            Activity activity = new Activity();
            activity.Title = textBoxTittle.Text;
            activity.EventPlanID = (int)comboBoxEventPlan.SelectedIndex;
            activity.Day = Convert.ToInt32(textBoxDay.Text);
            activity.StartedAt = dateTimePicker.Value.TimeOfDay;
            activity.ModeratorID = (int)comboBoxModerator.SelectedValue;
            activity.GroupsJury = JsonSerializer.Serialize(Id_Juri);

            DBConst.Model1.Activity.Add(activity);
            try 
            {
                DBConst.Model1.SaveChanges();
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message );
                return;
            }
            Close();
        }

        private void buttonAddJuri_Click(object sender, EventArgs e)
        {
            int id  = (int)comboBoxJuri.SelectedValue;
            if (!Id_Juri.Contains(id))
            {
                Id_Juri.Add(id);
                MessageBox.Show($"Пользователь с id {comboBoxJuri.SelectedValue} добавлен");
                return;
            }
            MessageBox.Show("нельзя добавить однорго или того же Жюри");
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }
        private List<int> Id_Juri = new List<int>();
        private void FormAddActivity_Load(object sender, EventArgs e)
        {
            eventBindingSource.DataSource = DBConst.Model1.Event.ToList();

            userBindingSource.DataSource = DBConst.Model1.User.Where(x => x.RoleID == 1).ToList();
            userBindingSource1.DataSource = DBConst.Model1.User.Where(x => x.RoleID == 2).ToList();
        }
    }
}
