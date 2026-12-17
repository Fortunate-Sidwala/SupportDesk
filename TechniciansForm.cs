
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SupportDesk
{
    public partial class TechniciansForm : Form
    {
        public TechniciansForm()
        {
            InitializeComponent();

            dgvTechnicians.CellClick += dgvTechnicians_CellClick;

            LoadTechnicians();
        }

        private void LoadTechnicians()
        {
            dgvTechnicians.Rows.Clear();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT
                        t.Technician,
                        COUNT(s.TicketID) AS AssignedTickets,
                        COUNT(CASE WHEN s.Status <> 'Resolved'
                            THEN 1 END) AS ActiveTickets,
                        COUNT(CASE WHEN s.Status = 'Resolved'
                            THEN 1 END) AS ResolvedTickets
                        FROM (VALUES ('Fortunate'), ('John'), ('Sarah'))
                            AS t(Technician)
                        LEFT JOIN dbo.Tickets s
                            ON t.Technician = s.AssignedTo
                        GROUP BY t.Technician
                        ORDER BY t.Technician";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            dgvTechnicians.Rows.Add(
                                reader["Technician"],
                                reader["AssignedTickets"],
                                reader["ActiveTickets"],
                                reader["ResolvedTickets"]
                            );
                        }
                    }
                }

                dgvTechnicians.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading technicians: " + ex.Message);
            }
        }

        private void dgvTechnicians_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            string technician = Convert.ToString(
                dgvTechnicians.Rows[e.RowIndex].Cells[0].Value);

            LoadAssignedTickets(technician);
        }

        private void LoadAssignedTickets(string technician)
        {
            dgvAssignedTickets.Rows.Clear();

            lblAssignedTickets.Text =
                "Assigned Tickets - " + technician;

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT TicketID, Subject,
                                     Priority, Status
                                     FROM dbo.Tickets
                                     WHERE AssignedTo = @Technician
                                     ORDER BY TicketID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Technician", technician);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string priority = reader["Priority"].ToString();
                                string status = reader["Status"].ToString();

                                int rowIndex = dgvAssignedTickets.Rows.Add(
                                    reader["TicketID"],
                                    reader["Subject"],
                                    priority,
                                    status
                                );

                                // Priority colours
                                if (priority == "High")
                                {
                                    dgvAssignedTickets.Rows[rowIndex].Cells[2].Style.BackColor = Color.LightCoral;
                                }
                                else if (priority == "Medium")
                                {
                                    dgvAssignedTickets.Rows[rowIndex].Cells[2].Style.BackColor = Color.Orange;
                                }
                                else if (priority == "Low")
                                {
                                    dgvAssignedTickets.Rows[rowIndex].Cells[2].Style.BackColor = Color.LightGreen;
                                }

                                // Status colours
                                if (status == "Open")
                                {
                                    dgvAssignedTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.LightBlue;
                                }
                                else if (status == "In Progress")
                                {
                                    dgvAssignedTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.Plum;
                                }
                                else if (status == "Pending")
                                {
                                    dgvAssignedTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.Orange;
                                }
                                else if (status == "Resolved")
                                {
                                    dgvAssignedTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.LightGreen;
                                }
                            }
                        }
                    }
                }

                dgvAssignedTickets.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading assigned tickets: " + ex.Message);
            }
        }
    }
}
