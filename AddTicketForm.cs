using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SupportDesk
{
    public partial class AddTicketForm : Form
    {
        public AddTicketForm()
        {
            InitializeComponent();
        }

        private void btnCancelTicket_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSaveTicket_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSubject.Text) ||
                string.IsNullOrWhiteSpace(txtDescription.Text) ||
                cmbPriority.SelectedIndex == -1 ||
                cmbAssignedTechnician.SelectedIndex == -1)
            {
                MessageBox.Show("Please fill in all ticket details.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (var connection = DatabaseConnection.GetConnection())
                {
                    connection.Open();

                    string query = @"INSERT INTO Tickets
                        (Subject, Description, Priority, AssignedTo, Status)
                        VALUES
                        (@Subject, @Description, @Priority, @AssignedTo, @Status)";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Subject", txtSubject.Text.Trim());
                        command.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                        command.Parameters.AddWithValue("@Priority", cmbPriority.Text);
                        command.Parameters.AddWithValue("@AssignedTo", cmbAssignedTechnician.Text);
                        command.Parameters.AddWithValue("@Status", "Open");

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Ticket saved successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving ticket: " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
