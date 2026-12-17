using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SupportDesk
{
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            LoadReports();

            Shown += (sender, e) =>
            {
                dgvStatusReport.ClearSelection();
                dgvPriorityReport.ClearSelection();
            };

            dgvStatusReport.SelectionChanged += (sender, e) =>
                dgvStatusReport.ClearSelection();

            dgvPriorityReport.SelectionChanged += (sender, e) =>
                dgvPriorityReport.ClearSelection();
        }

        private void LoadReports()
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Calculate resolution rate
                    string resolutionQuery = @"SELECT
                        COUNT(*) AS TotalTickets,
                        COUNT(CASE WHEN Status = 'Resolved'
                            THEN 1 END) AS ResolvedTickets
                        FROM dbo.Tickets";

                    using (SqlCommand command = new SqlCommand(resolutionQuery, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            int total = Convert.ToInt32(reader["TotalTickets"]);
                            int resolved = Convert.ToInt32(reader["ResolvedTickets"]);

                            double rate = total == 0
                                ? 0
                                : (double)resolved / total * 100;

                            lblResolutionRate.Text = rate.ToString("0.##") + "%";
                        }
                    }

                    // Load tickets by status
                    dgvStatusReport.Rows.Clear();

                    string statusQuery = @"SELECT
                        COUNT(CASE WHEN Status = 'Open'
                            THEN 1 END) AS OpenCount,
                        COUNT(CASE WHEN Status = 'In Progress'
                            THEN 1 END) AS InProgressCount,
                        COUNT(CASE WHEN Status = 'Pending'
                            THEN 1 END) AS PendingCount,
                        COUNT(CASE WHEN Status = 'Resolved'
                            THEN 1 END) AS ResolvedCount
                        FROM dbo.Tickets";

                    using (SqlCommand command = new SqlCommand(statusQuery, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dgvStatusReport.Rows.Add("Open", reader["OpenCount"]);
                            dgvStatusReport.Rows.Add("In Progress", reader["InProgressCount"]);
                            dgvStatusReport.Rows.Add("Pending", reader["PendingCount"]);
                            dgvStatusReport.Rows.Add("Resolved", reader["ResolvedCount"]);
                        }
                    }

                    // Status colours
                    dgvStatusReport.Rows[0].Cells[0].Style.BackColor = Color.LightBlue;
                    dgvStatusReport.Rows[1].Cells[0].Style.BackColor = Color.Plum;
                    dgvStatusReport.Rows[2].Cells[0].Style.BackColor = Color.Orange;
                    dgvStatusReport.Rows[3].Cells[0].Style.BackColor = Color.LightGreen;

                    // Load tickets by priority
                    dgvPriorityReport.Rows.Clear();

                    string priorityQuery = @"SELECT
                        COUNT(CASE WHEN Priority = 'High'
                            THEN 1 END) AS HighCount,
                        COUNT(CASE WHEN Priority = 'Medium'
                            THEN 1 END) AS MediumCount,
                        COUNT(CASE WHEN Priority = 'Low'
                            THEN 1 END) AS LowCount
                        FROM dbo.Tickets";

                    using (SqlCommand command = new SqlCommand(priorityQuery, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            dgvPriorityReport.Rows.Add("High", reader["HighCount"]);
                            dgvPriorityReport.Rows.Add("Medium", reader["MediumCount"]);
                            dgvPriorityReport.Rows.Add("Low", reader["LowCount"]);
                        }
                    }

                    // Priority colours
                    dgvPriorityReport.Rows[0].Cells[0].Style.BackColor = Color.LightCoral;
                    dgvPriorityReport.Rows[1].Cells[0].Style.BackColor = Color.Orange;
                    dgvPriorityReport.Rows[2].Cells[0].Style.BackColor = Color.LightGreen;

                    // Remove row selection
                    dgvStatusReport.ClearSelection();
                    dgvPriorityReport.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading reports: " + ex.Message);
            }
        }
    }
}