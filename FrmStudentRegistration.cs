using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using ULMSWinFormsApp.Models;
using ULMSWinFormsApp.Services;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmStudentRegistration : Form
    {
        // BUG FIX: Extracted registration logic into StudentService for testability
        private readonly StudentService _studentService = new StudentService();

        public FrmStudentRegistration()
        {
            InitializeComponent();
        }

        private void btnSaveStudent_Click(object sender, EventArgs e)
        {
            // BUG FIX 1: Original code used int.Parse(txtAge.Text) with no exception handling.
            //            This caused an unhandled FormatException crash on non-numeric input.
            //            Corrected: StudentService uses int.TryParse with range validation.
            // BUG FIX 2: Original code had no field validation — all blank fields were accepted.
            //            Corrected: StudentService validates all required fields before saving.

            StudentResult result = _studentService.RegisterStudent(
                txtStudentId.Text.Trim(),
                txtFullName.Text.Trim(),
                txtEmail.Text.Trim(),
                txtAge.Text.Trim(),
                cmbProgramme.Text.Trim());

            if (!result.IsValid)
            {
                MessageBox.Show(string.Join(Environment.NewLine, result.Errors),
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Student student = result.Student!;
            txtStudentOutput.Text =
                "Student saved successfully!" + Environment.NewLine +
                "Student ID: " + student.StudentId + Environment.NewLine +
                "Full Name: " + student.FullName + Environment.NewLine +
                "Email: " + student.Email + Environment.NewLine +
                "Age: " + student.Age + Environment.NewLine +
                "Programme: " + student.Programme;
        }

        private void btnClearStudent_Click(object sender, EventArgs e)
        {
            txtStudentId.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtAge.Clear();
            cmbProgramme.SelectedIndex = -1;
            txtStudentOutput.Clear();
            txtStudentId.Focus();
        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
