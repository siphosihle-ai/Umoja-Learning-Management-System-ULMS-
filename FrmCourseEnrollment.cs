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
    public partial class FrmCourseEnrollment : Form
    {
        // BUG FIX: Extracted enrollment logic into EnrollmentService for testability
        private readonly EnrollmentService _enrollmentService = new EnrollmentService();

        public FrmCourseEnrollment()
        {
            InitializeComponent();
        }

        private void btnEnroll_Click(object sender, EventArgs e)
        {
            // BUG FIX 1: Original code had no field validation — blank fields were accepted.
            //            Corrected: EnrollmentService validates all required fields.
            // BUG FIX 2: Original code had no duplicate enrollment check.
            //            A student could enroll in the same course multiple times.
            //            Corrected: EnrollmentService checks for existing enrollment before adding.

            EnrollmentResult result = _enrollmentService.Enroll(
                txtEnrollStudentId.Text.Trim(),
                txtEnrollStudentName.Text.Trim(),
                cmbCourse.Text.Trim(),
                cmbSemester.Text.Trim());

            if (!result.IsSuccess)
            {
                MessageBox.Show(result.Message, "Enrollment Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Enrollment enrollment = result.Enrollment!;
            txtEnrollmentOutput.Text =
                "Enrollment completed successfully!" + Environment.NewLine +
                "Student ID: " + enrollment.StudentId + Environment.NewLine +
                "Student Name: " + enrollment.StudentName + Environment.NewLine +
                "Course: " + enrollment.CourseName + Environment.NewLine +
                "Semester: " + enrollment.Semester;
        }

        private void btnClearEnrollment_Click(object sender, EventArgs e)
        {
            txtEnrollStudentId.Clear();
            txtEnrollStudentName.Clear();
            cmbCourse.SelectedIndex = -1;
            cmbSemester.SelectedIndex = -1;
            txtEnrollmentOutput.Clear();
            txtEnrollStudentId.Focus();
        }

        private void btnBackEnrollment_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
