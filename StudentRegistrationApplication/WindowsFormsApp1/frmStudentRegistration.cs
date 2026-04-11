using System;
using System.Collections;
using System.Drawing;
using System.Linq.Expressions;
using System.Windows.Forms;
namespace StudentRegistrationApplication
{
    public partial class frmStudentRegistration : Form
    {
        public frmStudentRegistration()
        {
            InitializeComponent();
            LoadDate();
        }
        private void LoadDate() {

            daySelect.Items.Clear();
            for (int i = 1; i <= 31; i++)
            {
                daySelect.Items.Add(i.ToString());
            }

            string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            foreach (string month in months)
                monthSelect.Items.Add(month);

            for (int i = DateTime.Now.Year; i >= 1950; i--)
                yearSelect.Items.Add(i.ToString());

            monthSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            daySelect.DropDownStyle = ComboBoxStyle.DropDownList;
            yearSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            monthSelect.SelectedIndexChanged += AdjustDays;
            yearSelect.SelectedIndexChanged += AdjustDays;

            ArrayList programs = new ArrayList();
            programs.Add("Bachelor of Science in Computer Science");
            programs.Add("Bachelor of Science in Information Technology");
            programs.Add("Bachelor of Science in Information Systems");
            programs.Add("Bachelor of Science in Computer Engineering");

            foreach (string program in programs)
                programSelect.Items.Add(program);

            programSelect.DropDownStyle = ComboBoxStyle.DropDownList;
        }
        private void AdjustDays(object sender, EventArgs e)
        {
            if (monthSelect.SelectedIndex == -1 || yearSelect.SelectedIndex == -1) return;
            int month = monthSelect.SelectedIndex + 1;
            int year = int.Parse(yearSelect.Text);
            int daysInMonth = DateTime.DaysInMonth(year, month);
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            string lastName = lastNameBox.Text.Trim();
            string firstName = firstNameBox.Text.Trim();
            string middleName = middleNameBox.Text.Trim();
            string gender = "";
            string program = programSelect.Text.Trim();
            if (maleRadio.Checked)
                gender = "Male";
            else if (femaleRadio.Checked)
                gender = "Female";
            if (lastName == "" || firstName == "" || middleName == "" ||
                gender == "" || program == "" ||
                daySelect.SelectedIndex == -1 ||
                monthSelect.SelectedIndex == -1 ||
                yearSelect.SelectedIndex == -1 ||
                programSelect.SelectedIndex == -1)
            {
                MessageBox.Show("Please complete all required fields!",
                                "Missing Information",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                return;
            }
            string day = daySelect.Text;
            string month = monthSelect.Text;
            string year = yearSelect.Text;
            string programs = programSelect.Text;
            MessageBox.Show(
                "Student name: " + firstName + " " + middleName + " " + lastName +
                "\nGender: " + gender +
                "\nDate of birth: " + day + "/" + month + "/" + year +
				"\nProgram: " + programs,
				"Student Information",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
            lastNameBox.Clear();
            firstNameBox.Clear();
            middleNameBox.Clear();
            maleRadio.Checked = false;
            femaleRadio.Checked = false;
            daySelect.Items.Clear();
            monthSelect.SelectedIndex = -1;
            yearSelect.SelectedIndex = -1;
            programSelect.SelectedIndex = -1;
        }
        private void frmStudentRegistration_Load(object sender, EventArgs e)
        {
        }
        private void openFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {
        }

        private void uploadImageButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
                {
                try
                {
                    studPicBox.Image = Image.FromFile(openFileDialog1.FileName);
                }
             catch (Exception ex)
                {
                    MessageBox.Show("Error. " + ex.Message,
                        "Image Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                }
            }
        }

        private void studPicBox_Click(object sender, EventArgs e)
        {

        }
    }
}