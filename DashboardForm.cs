
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SupportDesk
{
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            LoadDashboard();
        }

        private void LoadDashboard()
        {
            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    // Load dashboard statistics
                    string countQuery = @"SELECT
                        COUNT(CASE WHEN Status = 'Open' THEN 1 END) AS OpenCount,
                        COUNT(CASE WHEN Status = 'Resolved' THEN 1 END) AS ResolvedCount,
                        COUNT(CASE WHEN Priority = 'High'
                            AND Status <> 'Resolved' THEN 1 END) AS UrgentCount,
                        COUNT(CASE WHEN Status = 'Pending' THEN 1 END) AS PendingCount
                        FROM dbo.Tickets";

                    using (SqlCommand command = new SqlCommand(countQuery, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblOpenCount.Text = reader["OpenCount"].ToString();
                            lblResolvedCount.Text = reader["ResolvedCount"].ToString();
                            lblUrgentCount.Text = reader["UrgentCount"].ToString();
                            lblPendingCount.Text = reader["PendingCount"].ToString();
                        }
                    }

                    // Load recent tickets
                    dgvRecentTickets.Rows.Clear();

                    string ticketQuery = @"SELECT TOP 10
                        TicketID, Subject, Priority, Status, AssignedTo
                        FROM dbo.Tickets
                        ORDER BY TicketID DESC";

                    using (SqlCommand command = new SqlCommand(ticketQuery, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string priority = reader["Priority"].ToString();
                            string status = reader["Status"].ToString();

                            int rowIndex = dgvRecentTickets.Rows.Add(
                                reader["TicketID"],
                                reader["Subject"],
                                priority,
                                status,
                                reader["AssignedTo"]
                            );

                            // Priority colour coding
                            if (priority == "High")
                            {
                                dgvRecentTickets.Rows[rowIndex].Cells[2].Style.BackColor = Color.LightCoral;
                            }
                            else if (priority == "Medium")
                            {
                                dgvRecentTickets.Rows[rowIndex].Cells[2].Style.BackColor = Color.Orange;
                            }
                            else if (priority == "Low")
                            {
                                dgvRecentTickets.Rows[rowIndex].Cells[2].Style.BackColor = Color.LightGreen;
                            }

                            // Status colour coding
                            if (status == "Open")
                            {
                                dgvRecentTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.LightBlue;
                            }
                            else if (status == "In Progress")
                            {
                                dgvRecentTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.Plum;
                            }
                            else if (status == "Pending")
                            {
                                dgvRecentTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.Orange;
                            }
                            else if (status == "Resolved")
                            {
                                dgvRecentTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.LightGreen;
                            }
                        }
                    }

                    dgvRecentTickets.ClearSelection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading dashboard: " + ex.Message);
            }
        }

        private void lblOpenCount_Click(object sender, EventArgs e)
        {

        }

        private void lblPendingTickets_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadDashboard();
        }

        private void btnTickets_Click(object sender, EventArgs e)
        {
            using (TicketsForms ticketsForm = new TicketsForms())
            {
                ticketsForm.ShowDialog();
            }

            LoadDashboard();
        }

        private void btnTechnicians_Click(object sender, EventArgs e)
        {
            using (TechniciansForm techniciansForm = new TechniciansForm())
            {
                techniciansForm.ShowDialog();
            }
        }

        private void btnReports_Click(object sender, EventArgs e)
        {
            using (ReportsForm reportsForm = new ReportsForm())
            {
                reportsForm.ShowDialog();
            }
        }
    }
}
