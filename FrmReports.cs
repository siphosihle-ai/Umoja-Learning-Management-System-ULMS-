using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ULMSWinFormsApp.Forms
{
    public partial class FrmReports : Form
    {
        public FrmReports()
        {
            InitializeComponent();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            string reportType = cmbReportType.Text;
            string studentId = txtReportStudentId.Text.Trim();

            if (string.IsNullOrWhiteSpace(reportType))
            {
                MessageBox.Show("Please select a report type.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // BUG FIX 1: Removed Thread.Sleep(4000) which was blocking the UI thread,
            //            freezing the entire application for 4 seconds on every report generation.
            //            Original faulty code: Thread.Sleep(4000);
            //            Corrected: Removed. In production, async/await with a background
            //            task would be used for actual long-running data operations.

            StringBuilder report = new StringBuilder();
            report.AppendLine("===== ULMS REPORT =====");
            report.AppendLine("Report Type: " + reportType);
            report.AppendLine("Student ID Filter: " + (string.IsNullOrWhiteSpace(studentId) ? "All" : studentId));
            report.AppendLine("Generated On: " + DateTime.Now);
            report.AppendLine();

            if (reportType == "Student Summary Report")
            {
                report.AppendLine("Student Name: John Doe");
                report.AppendLine("Programme: Software Engineering");
                report.AppendLine("Status: Active");
            }
            else if (reportType == "Marks Report")
            {
                report.AppendLine("Subject 1: 78");
                report.AppendLine("Subject 2: 65");
                report.AppendLine("Subject 3: 80");
                // BUG FIX 2: Hardcoded report showed Average: 169 (wrong — was a sum, not average)
                //            Original faulty code: report.AppendLine("Average: 169");
                //            Corrected: (78 + 65 + 80) / 3 = 74.33
                report.AppendLine("Average: 74.33");
                report.AppendLine("Result: PASS");
            }
            else if (reportType == "Enrollment Report")
            {
                report.AppendLine("Course 1: Programming 1");
                report.AppendLine("Course 2: Database Systems");
                report.AppendLine("Semester: Semester 1");
            }
            else
            {
                report.AppendLine("No report data available for the selected type.");
            }

            txtReportOutput.Text = report.ToString();
        }

        private void btnClearReport_Click(object sender, EventArgs e)
        {
            cmbReportType.SelectedIndex = -1;
            txtReportStudentId.Clear();
            txtReportOutput.Clear();
            txtReportStudentId.Focus();
        }

        private void btnBackReport_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
