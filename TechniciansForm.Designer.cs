namespace SupportDesk
{
    partial class TechniciansForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTechniciansHeading = new Label();
            dgvTechnicians = new DataGridView();
            Technician = new DataGridViewTextBoxColumn();
            AssignedTickets = new DataGridViewTextBoxColumn();
            ActiveTickets = new DataGridViewTextBoxColumn();
            ReslovedTickets = new DataGridViewTextBoxColumn();
            lblAssignedTickets = new Label();
            dgvAssignedTickets = new DataGridView();
            TicketID = new DataGridViewTextBoxColumn();
            Subject = new DataGridViewTextBoxColumn();
            Priority = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvTechnicians).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvAssignedTickets).BeginInit();
            SuspendLayout();
            // 
            // lblTechniciansHeading
            // 
            lblTechniciansHeading.AutoSize = true;
            lblTechniciansHeading.BackColor = Color.Transparent;
            lblTechniciansHeading.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTechniciansHeading.ForeColor = Color.DarkSlateGray;
            lblTechniciansHeading.Location = new Point(20, 20);
            lblTechniciansHeading.Name = "lblTechniciansHeading";
            lblTechniciansHeading.Size = new Size(408, 54);
            lblTechniciansHeading.TabIndex = 0;
            lblTechniciansHeading.Text = "Technician Overview";
            // 
            // dgvTechnicians
            // 
            dgvTechnicians.AllowUserToAddRows = false;
            dgvTechnicians.AllowUserToDeleteRows = false;
            dgvTechnicians.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTechnicians.BackgroundColor = Color.White;
            dgvTechnicians.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTechnicians.Columns.AddRange(new DataGridViewColumn[] { Technician, AssignedTickets, ActiveTickets, ReslovedTickets });
            dgvTechnicians.Location = new Point(20, 100);
            dgvTechnicians.MultiSelect = false;
            dgvTechnicians.Name = "dgvTechnicians";
            dgvTechnicians.ReadOnly = true;
            dgvTechnicians.RowHeadersVisible = false;
            dgvTechnicians.RowHeadersWidth = 62;
            dgvTechnicians.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTechnicians.Size = new Size(920, 250);
            dgvTechnicians.TabIndex = 1;
            // 
            // Technician
            // 
            Technician.HeaderText = "Technician";
            Technician.MinimumWidth = 8;
            Technician.Name = "Technician";
            Technician.ReadOnly = true;
            // 
            // AssignedTickets
            // 
            AssignedTickets.HeaderText = "Assigned Tickets";
            AssignedTickets.MinimumWidth = 8;
            AssignedTickets.Name = "AssignedTickets";
            AssignedTickets.ReadOnly = true;
            // 
            // ActiveTickets
            // 
            ActiveTickets.HeaderText = "Active Tickets";
            ActiveTickets.MinimumWidth = 8;
            ActiveTickets.Name = "ActiveTickets";
            ActiveTickets.ReadOnly = true;
            // 
            // ReslovedTickets
            // 
            ReslovedTickets.HeaderText = "Resolved Tickets";
            ReslovedTickets.MinimumWidth = 8;
            ReslovedTickets.Name = "ReslovedTickets";
            ReslovedTickets.ReadOnly = true;
            // 
            // lblAssignedTickets
            // 
            lblAssignedTickets.AutoSize = true;
            lblAssignedTickets.BackColor = Color.Transparent;
            lblAssignedTickets.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssignedTickets.ForeColor = Color.DarkSlateGray;
            lblAssignedTickets.Location = new Point(30, 365);
            lblAssignedTickets.Name = "lblAssignedTickets";
            lblAssignedTickets.Size = new Size(234, 38);
            lblAssignedTickets.TabIndex = 2;
            lblAssignedTickets.Text = "Assigned Tickets";
            // 
            // dgvAssignedTickets
            // 
            dgvAssignedTickets.AllowUserToAddRows = false;
            dgvAssignedTickets.AllowUserToDeleteRows = false;
            dgvAssignedTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvAssignedTickets.BackgroundColor = Color.White;
            dgvAssignedTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAssignedTickets.Columns.AddRange(new DataGridViewColumn[] { TicketID, Subject, Priority, Status });
            dgvAssignedTickets.Location = new Point(20, 410);
            dgvAssignedTickets.MultiSelect = false;
            dgvAssignedTickets.Name = "dgvAssignedTickets";
            dgvAssignedTickets.ReadOnly = true;
            dgvAssignedTickets.RowHeadersVisible = false;
            dgvAssignedTickets.RowHeadersWidth = 62;
            dgvAssignedTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAssignedTickets.Size = new Size(920, 213);
            dgvAssignedTickets.TabIndex = 3;
            // 
            // TicketID
            // 
            TicketID.FillWeight = 45F;
            TicketID.HeaderText = "Ticket ID";
            TicketID.MinimumWidth = 8;
            TicketID.Name = "TicketID";
            TicketID.ReadOnly = true;
            // 
            // Subject
            // 
            Subject.FillWeight = 195F;
            Subject.HeaderText = "Subject";
            Subject.MinimumWidth = 8;
            Subject.Name = "Subject";
            Subject.ReadOnly = true;
            // 
            // Priority
            // 
            Priority.FillWeight = 75F;
            Priority.HeaderText = "Priority";
            Priority.MinimumWidth = 8;
            Priority.Name = "Priority";
            Priority.ReadOnly = true;
            // 
            // Status
            // 
            Status.FillWeight = 85F;
            Status.HeaderText = "Status";
            Status.MinimumWidth = 8;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // TechniciansForm
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1076, 665);
            Controls.Add(dgvAssignedTickets);
            Controls.Add(lblAssignedTickets);
            Controls.Add(dgvTechnicians);
            Controls.Add(lblTechniciansHeading);
            Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            MaximizeBox = false;
            Name = "TechniciansForm";
            Text = "SupportDesk | Technicians";
            ((System.ComponentModel.ISupportInitialize)dgvTechnicians).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvAssignedTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTechniciansHeading;
        private DataGridView dgvTechnicians;
        private DataGridViewTextBoxColumn Technician;
        private DataGridViewTextBoxColumn AssignedTickets;
        private DataGridViewTextBoxColumn ActiveTickets;
        private DataGridViewTextBoxColumn ReslovedTickets;
        private Label lblAssignedTickets;
        private DataGridView dgvAssignedTickets;
        private DataGridViewTextBoxColumn TicketID;
        private DataGridViewTextBoxColumn Subject;
        private DataGridViewTextBoxColumn Priority;
        private DataGridViewTextBoxColumn Status;
    }
}