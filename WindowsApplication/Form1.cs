
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentRegistrationApp
{
    public partial class frmWindowsApplication : Form
    {
        public frmWindowsApplication()
        {
            InitializeComponent();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void frmStudentRegistration_Load(object sender, EventArgs e)
        {
            for (int day = 1; day <= 31; day++)
            {
                cmbDay.Items.Add(day);
            }
            cmbDay.Text = "-Day-";

            string[] months = { "January", "February", "March", "April", "May", "June",
                                 "July", "August", "September", "October", "November", "December" };
            foreach (string month in months)
            {
                cmbMonth.Items.Add(month);
            }
            cmbMonth.Text = "-Month-";

            for (int year = 1940; year <= DateTime.Now.Year; year++)
            {
                cmbYear.Items.Add(year);
            }
            cmbYear.Text = "-Year-";

            String[] courses = { "Bachelor of science in Computer Science", "Bachelor of science in Information Technology", "Bachelor of science in Information Systems" ,
                "Bachelor of science in Computer Engineering"};
            foreach (String course in courses)
            {
                cmbCourse.Items.Add(course);
            }
            cmbCourse.Text = "-Select Course-";
        }

        private void registerStudentBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLastN.Text) ||
                string.IsNullOrWhiteSpace(txtFirstN.Text) ||
                string.IsNullOrWhiteSpace(txtMiddleN.Text) ||
                cmbCourse.SelectedIndex == -1 ||
                cmbDay.SelectedIndex == -1 ||
                cmbMonth.SelectedIndex == -1 ||
                cmbYear.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all fields and select options.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            String lastName = txtLastN.Text;
            String firstName = txtFirstN.Text;
            String middleName = txtMiddleN.Text;
            String course = cmbCourse.SelectedItem?.ToString() ?? "N/A";
            String birthDate = $"{cmbMonth.SelectedItem}/{cmbDay.SelectedItem}/{cmbYear.SelectedItem}";
            String gender = rdBtnFemale.Checked ? "Female" : rdBtnMale.Checked ? "Male" : "N/A";

            String message = $"Student Name: {lastName}, {firstName} {middleName}\n" +
                             $"Gender: {gender}\n" +
                             $"Date of birth: {birthDate}\n" +
                             $"Program: {course}\n";

            MessageBox.Show(message, "Registration Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        private void txtLastN_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtFirstN_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCourse_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
