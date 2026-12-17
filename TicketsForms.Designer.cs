namespace SupportDesk
{
    partial class TicketsForms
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
            lblTicketHeading = new Label();
            button1 = new Button();
            dgvTickets = new DataGridView();
            TicketID = new DataGridViewTextBoxColumn();
            Subject = new DataGridViewTextBoxColumn();
            Priority = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            AssignedTo = new DataGridViewTextBoxColumn();
            lblUpdateStatus = new Label();
            lblTicketStatus = new Label();
            cmbUpdateStatus = new ComboBox();
            lblTechnicianResponse = new Label();
            txtResolutionNotes = new TextBox();
            btnUpdateTicket = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            SuspendLayout();
            // 
            // lblTicketHeading
            // 
            lblTicketHeading.AutoSize = true;
            lblTicketHeading.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketHeading.ForeColor = Color.DarkSlateGray;
            lblTicketHeading.Location = new Point(12, 9);
            lblTicketHeading.Name = "lblTicketHeading";
            lblTicketHeading.Size = new Size(398, 54);
            lblTicketHeading.TabIndex = 0;
            lblTicketHeading.Text = "Ticket Management";
            lblTicketHeading.Click += lblTicketHeading_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSlateGray;
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(762, 18);
            button1.Name = "button1";
            button1.Size = new Size(190, 45);
            button1.TabIndex = 1;
            button1.Text = "Add New Ticket";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dgvTickets
            // 
            dgvTickets.AllowUserToAddRows = false;
            dgvTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTickets.BackgroundColor = Color.White;
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Columns.AddRange(new DataGridViewColumn[] { TicketID, Subject, Priority, Status, AssignedTo });
            dgvTickets.Location = new Point(12, 133);
            dgvTickets.MultiSelect = false;
            dgvTickets.Name = "dgvTickets";
            dgvTickets.ReadOnly = true;
            dgvTickets.RowHeadersVisible = false;
            dgvTickets.RowHeadersWidth = 62;
            dgvTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTickets.Size = new Size(954, 271);
            dgvTickets.TabIndex = 2;
            dgvTickets.CellClick += dgvTickets_CellClick;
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
            Subject.FillWeight = 185F;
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
            Status.FillWeight = 95F;
            Status.HeaderText = "Status";
            Status.MinimumWidth = 8;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // AssignedTo
            // 
            AssignedTo.HeaderText = "Assigned To";
            AssignedTo.MinimumWidth = 8;
            AssignedTo.Name = "AssignedTo";
            AssignedTo.ReadOnly = true;
            // 
            // lblUpdateStatus
            // 
            lblUpdateStatus.AutoSize = true;
            lblUpdateStatus.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUpdateStatus.ForeColor = Color.DarkSlateGray;
            lblUpdateStatus.Location = new Point(323, 82);
            lblUpdateStatus.Name = "lblUpdateStatus";
            lblUpdateStatus.Size = new Size(317, 38);
            lblUpdateStatus.TabIndex = 3;
            lblUpdateStatus.Text = "Update Selected Ticket";
            // 
            // lblTicketStatus
            // 
            lblTicketStatus.AutoSize = true;
            lblTicketStatus.BackColor = Color.Transparent;
            lblTicketStatus.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketStatus.ForeColor = Color.DarkSlateGray;
            lblTicketStatus.Location = new Point(762, 407);
            lblTicketStatus.Name = "lblTicketStatus";
            lblTicketStatus.Size = new Size(135, 28);
            lblTicketStatus.TabIndex = 4;
            lblTicketStatus.Text = "Ticket Status";
            // 
            // cmbUpdateStatus
            // 
            cmbUpdateStatus.BackColor = Color.White;
            cmbUpdateStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUpdateStatus.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbUpdateStatus.ForeColor = Color.DarkSlateGray;
            cmbUpdateStatus.FormattingEnabled = true;
            cmbUpdateStatus.Items.AddRange(new object[] { "Open", "In Progress", "Pending", "Resolved" });
            cmbUpdateStatus.Location = new Point(724, 438);
            cmbUpdateStatus.Name = "cmbUpdateStatus";
            cmbUpdateStatus.Size = new Size(200, 36);
            cmbUpdateStatus.TabIndex = 5;
            // 
            // lblTechnicianResponse
            // 
            lblTechnicianResponse.AutoSize = true;
            lblTechnicianResponse.BackColor = Color.Transparent;
            lblTechnicianResponse.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTechnicianResponse.ForeColor = Color.DarkSlateGray;
            lblTechnicianResponse.Location = new Point(12, 407);
            lblTechnicianResponse.Name = "lblTechnicianResponse";
            lblTechnicianResponse.Size = new Size(207, 28);
            lblTechnicianResponse.TabIndex = 6;
            lblTechnicianResponse.Text = "Technician Response";
            // 
            // txtResolutionNotes
            // 
            txtResolutionNotes.BorderStyle = BorderStyle.FixedSingle;
            txtResolutionNotes.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtResolutionNotes.ForeColor = Color.DarkSlateGray;
            txtResolutionNotes.Location = new Point(12, 438);
            txtResolutionNotes.Multiline = true;
            txtResolutionNotes.Name = "txtResolutionNotes";
            txtResolutionNotes.ScrollBars = ScrollBars.Vertical;
            txtResolutionNotes.Size = new Size(661, 80);
            txtResolutionNotes.TabIndex = 7;
            // 
            // btnUpdateTicket
            // 
            btnUpdateTicket.BackColor = Color.DarkSlateGray;
            btnUpdateTicket.Cursor = Cursors.Hand;
            btnUpdateTicket.FlatAppearance.BorderSize = 0;
            btnUpdateTicket.FlatStyle = FlatStyle.Flat;
            btnUpdateTicket.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUpdateTicket.ForeColor = Color.White;
            btnUpdateTicket.Location = new Point(394, 537);
            btnUpdateTicket.Name = "btnUpdateTicket";
            btnUpdateTicket.Size = new Size(170, 45);
            btnUpdateTicket.TabIndex = 8;
            btnUpdateTicket.Text = "Update Ticket";
            btnUpdateTicket.UseVisualStyleBackColor = false;
            btnUpdateTicket.Click += btnUpdateTicket_Click;
            // 
            // TicketsForms
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 594);
            Controls.Add(btnUpdateTicket);
            Controls.Add(txtResolutionNotes);
            Controls.Add(lblTechnicianResponse);
            Controls.Add(cmbUpdateStatus);
            Controls.Add(lblTicketStatus);
            Controls.Add(lblUpdateStatus);
            Controls.Add(dgvTickets);
            Controls.Add(button1);
            Controls.Add(lblTicketHeading);
            Name = "TicketsForms";
            Text = "SupportDesk | Tickets";
            Load += TicketsForms_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTicketHeading;
        private Button button1;
        private DataGridView dgvTickets;
        private Label lblUpdateStatus;
        private Label lblTicketStatus;
        private ComboBox cmbUpdateStatus;
        private Label lblTechnicianResponse;
        private TextBox txtResolutionNotes;
        private Button btnUpdateTicket;
        private DataGridViewTextBoxColumn TicketID;
        private DataGridViewTextBoxColumn Subject;
        private DataGridViewTextBoxColumn Priority;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn AssignedTo;
    }
}