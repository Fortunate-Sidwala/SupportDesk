
using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SupportDesk
{
    public partial class TicketsForms : Form
    {
        public TicketsForms()
        {
            InitializeComponent();
            LoadTickets();
        }

        private void LoadTickets()
        {
            dgvTickets.Rows.Clear();

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT TicketID, Subject, Priority,
                                     Status, AssignedTo
                                     FROM dbo.Tickets
                                     ORDER BY TicketID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string priority = reader["Priority"].ToString();
                            string status = reader["Status"].ToString();

                            int rowIndex = dgvTickets.Rows.Add(
                                reader["TicketID"],
                                reader["Subject"],
                                priority,
                                status,
                                reader["AssignedTo"]
                            );

                            // Priority colour coding
                            if (priority == "High")
                            {
                                dgvTickets.Rows[rowIndex].Cells[2].Style.BackColor = Color.LightCoral;
                            }
                            else if (priority == "Medium")
                            {
                                dgvTickets.Rows[rowIndex].Cells[2].Style.BackColor = Color.Orange;
                            }
                            else if (priority == "Low")
                            {
                                dgvTickets.Rows[rowIndex].Cells[2].Style.BackColor = Color.LightGreen;
                            }

                            // Status colour coding
                            if (status == "Open")
                            {
                                dgvTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.LightBlue;
                            }
                            else if (status == "In Progress")
                            {
                                dgvTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.Plum;
                            }
                            else if (status == "Pending")
                            {
                                dgvTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.Orange;
                            }
                            else if (status == "Resolved")
                            {
                                dgvTickets.Rows[rowIndex].Cells[3].Style.BackColor = Color.LightGreen;
                            }
                        }
                    }
                }

                dgvTickets.ClearSelection();
                txtResolutionNotes.Clear();
                cmbUpdateStatus.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading tickets: " + ex.Message);
            }
        }

        private void TicketsForms_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddTicketForm addForm = new AddTicketForm();

            if (addForm.ShowDialog() == DialogResult.OK)
            {
                LoadTickets();
            }
        }

        private void lblTicketHeading_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdateTicket_Click(object sender, EventArgs e)
        {
            if (dgvTickets.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a ticket.");
                return;
            }

            if (cmbUpdateStatus.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a status.");
                return;
            }

            int ticketID = Convert.ToInt32(
                dgvTickets.SelectedRows[0].Cells[0].Value);

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"UPDATE dbo.Tickets
                                     SET Status = @Status,
                                         ResolutionNotes = @ResolutionNotes
                                     WHERE TicketID = @TicketID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Status", cmbUpdateStatus.Text);

                        command.Parameters.AddWithValue(
                            "@ResolutionNotes", txtResolutionNotes.Text.Trim());

                        command.Parameters.AddWithValue(
                            "@TicketID", ticketID);

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ticket updated successfully!");

                LoadTickets();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating ticket: " + ex.Message);
            }
        }

        private void dgvTickets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int ticketID = Convert.ToInt32(
                dgvTickets.Rows[e.RowIndex].Cells[0].Value);

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"SELECT Status, ResolutionNotes
                                     FROM dbo.Tickets
                                     WHERE TicketID = @TicketID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TicketID", ticketID);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                cmbUpdateStatus.Text =
                                    reader["Status"].ToString();

                                txtResolutionNotes.Text =
                                    reader["ResolutionNotes"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading ticket: " + ex.Message);
            }
        }
    }
}

