namespace SupportDesk
{
    partial class DashboardForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlSidebar = new Panel();
            btnReports = new Button();
            btnTechnicians = new Button();
            btnDashboard = new Button();
            btnTickets = new Button();
            LbLAppTitle = new Label();
            lblDashboardHeading = new Label();
            pnlOpenTickets = new Panel();
            lblOpenCount = new Label();
            lblOpenTickets = new Label();
            pnlPendingTickets = new Panel();
            lblPendingCount = new Label();
            lblPendingTickets = new Label();
            pnlResolvedTickets = new Panel();
            lblResolvedCount = new Label();
            lblResolvedTickets = new Label();
            pnlUrgentTickets = new Panel();
            lblUrgentCount = new Label();
            lblUrgentTickets = new Label();
            lblRecentTickets = new Label();
            dgvRecentTickets = new DataGridView();
            TicketID = new DataGridViewTextBoxColumn();
            Subject = new DataGridViewTextBoxColumn();
            Priority = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            AssignedTo = new DataGridViewTextBoxColumn();
            pnlSidebar.SuspendLayout();
            pnlOpenTickets.SuspendLayout();
            pnlPendingTickets.SuspendLayout();
            pnlResolvedTickets.SuspendLayout();
            pnlUrgentTickets.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentTickets).BeginInit();
            SuspendLayout();
            // 
            // pnlSidebar
            // 
            pnlSidebar.BackColor = Color.DarkSlateGray;
            pnlSidebar.Controls.Add(btnReports);
            pnlSidebar.Controls.Add(btnTechnicians);
            pnlSidebar.Controls.Add(btnDashboard);
            pnlSidebar.Controls.Add(btnTickets);
            pnlSidebar.Controls.Add(LbLAppTitle);
            pnlSidebar.Location = new Point(0, 0);
            pnlSidebar.Name = "pnlSidebar";
            pnlSidebar.Size = new Size(230, 750);
            pnlSidebar.TabIndex = 0;
            // 
            // btnReports
            // 
            btnReports.BackColor = Color.SlateGray;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(15, 250);
            btnReports.Name = "btnReports";
            btnReports.Size = new Size(190, 45);
            btnReports.TabIndex = 5;
            btnReports.Text = "Reports";
            btnReports.UseVisualStyleBackColor = false;
            btnReports.Click += btnReports_Click;
            // 
            // btnTechnicians
            // 
            btnTechnicians.BackColor = Color.SlateGray;
            btnTechnicians.FlatStyle = FlatStyle.Flat;
            btnTechnicians.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTechnicians.ForeColor = Color.White;
            btnTechnicians.Location = new Point(15, 200);
            btnTechnicians.Name = "btnTechnicians";
            btnTechnicians.Size = new Size(190, 45);
            btnTechnicians.TabIndex = 4;
            btnTechnicians.Text = "Technicians";
            btnTechnicians.UseVisualStyleBackColor = false;
            btnTechnicians.Click += btnTechnicians_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.SlateGray;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(15, 100);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(190, 45);
            btnDashboard.TabIndex = 3;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // btnTickets
            // 
            btnTickets.BackColor = Color.SlateGray;
            btnTickets.FlatStyle = FlatStyle.Flat;
            btnTickets.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnTickets.ForeColor = Color.White;
            btnTickets.Location = new Point(15, 150);
            btnTickets.Name = "btnTickets";
            btnTickets.Size = new Size(190, 45);
            btnTickets.TabIndex = 2;
            btnTickets.Text = "Tickets";
            btnTickets.UseVisualStyleBackColor = false;
            btnTickets.Click += btnTickets_Click;
            // 
            // LbLAppTitle
            // 
            LbLAppTitle.AutoSize = true;
            LbLAppTitle.BackColor = Color.Transparent;
            LbLAppTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            LbLAppTitle.ForeColor = Color.White;
            LbLAppTitle.Location = new Point(0, 0);
            LbLAppTitle.Name = "LbLAppTitle";
            LbLAppTitle.Size = new Size(239, 48);
            LbLAppTitle.TabIndex = 1;
            LbLAppTitle.Text = "SupportDesk";
            // 
            // lblDashboardHeading
            // 
            lblDashboardHeading.AutoSize = true;
            lblDashboardHeading.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardHeading.ForeColor = Color.DarkSlateGray;
            lblDashboardHeading.Location = new Point(512, 38);
            lblDashboardHeading.Name = "lblDashboardHeading";
            lblDashboardHeading.Size = new Size(419, 54);
            lblDashboardHeading.TabIndex = 1;
            lblDashboardHeading.Text = "Dashboard Overview";
            // 
            // pnlOpenTickets
            // 
            pnlOpenTickets.BackColor = Color.White;
            pnlOpenTickets.BorderStyle = BorderStyle.FixedSingle;
            pnlOpenTickets.Controls.Add(lblOpenCount);
            pnlOpenTickets.Controls.Add(lblOpenTickets);
            pnlOpenTickets.Location = new Point(245, 100);
            pnlOpenTickets.Name = "pnlOpenTickets";
            pnlOpenTickets.Size = new Size(210, 130);
            pnlOpenTickets.TabIndex = 2;
            // 
            // lblOpenCount
            // 
            lblOpenCount.AutoSize = true;
            lblOpenCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblOpenCount.ForeColor = Color.DarkSlateGray;
            lblOpenCount.Location = new Point(51, 49);
            lblOpenCount.Name = "lblOpenCount";
            lblOpenCount.Size = new Size(84, 65);
            lblOpenCount.TabIndex = 1;
            lblOpenCount.Text = "24";
            lblOpenCount.Click += lblOpenCount_Click;
            // 
            // lblOpenTickets
            // 
            lblOpenTickets.AutoSize = true;
            lblOpenTickets.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOpenTickets.ForeColor = Color.DimGray;
            lblOpenTickets.Location = new Point(34, 10);
            lblOpenTickets.Name = "lblOpenTickets";
            lblOpenTickets.Size = new Size(124, 28);
            lblOpenTickets.TabIndex = 0;
            lblOpenTickets.Text = "Open Tickets";
            // 
            // pnlPendingTickets
            // 
            pnlPendingTickets.BackColor = Color.White;
            pnlPendingTickets.BorderStyle = BorderStyle.FixedSingle;
            pnlPendingTickets.Controls.Add(lblPendingCount);
            pnlPendingTickets.Controls.Add(lblPendingTickets);
            pnlPendingTickets.Location = new Point(956, 100);
            pnlPendingTickets.Name = "pnlPendingTickets";
            pnlPendingTickets.Size = new Size(210, 130);
            pnlPendingTickets.TabIndex = 3;
            // 
            // lblPendingCount
            // 
            lblPendingCount.AutoSize = true;
            lblPendingCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPendingCount.ForeColor = Color.DarkSlateGray;
            lblPendingCount.Location = new Point(74, 49);
            lblPendingCount.Name = "lblPendingCount";
            lblPendingCount.Size = new Size(56, 65);
            lblPendingCount.TabIndex = 1;
            lblPendingCount.Text = "8";
            // 
            // lblPendingTickets
            // 
            lblPendingTickets.AutoSize = true;
            lblPendingTickets.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPendingTickets.ForeColor = Color.DimGray;
            lblPendingTickets.Location = new Point(38, 5);
            lblPendingTickets.Name = "lblPendingTickets";
            lblPendingTickets.Size = new Size(147, 28);
            lblPendingTickets.TabIndex = 0;
            lblPendingTickets.Text = "Pending Tickets";
            // 
            // pnlResolvedTickets
            // 
            pnlResolvedTickets.BackColor = Color.White;
            pnlResolvedTickets.BorderStyle = BorderStyle.FixedSingle;
            pnlResolvedTickets.Controls.Add(lblResolvedCount);
            pnlResolvedTickets.Controls.Add(lblResolvedTickets);
            pnlResolvedTickets.Location = new Point(496, 100);
            pnlResolvedTickets.Name = "pnlResolvedTickets";
            pnlResolvedTickets.Size = new Size(210, 130);
            pnlResolvedTickets.TabIndex = 4;
            // 
            // lblResolvedCount
            // 
            lblResolvedCount.AutoSize = true;
            lblResolvedCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResolvedCount.ForeColor = Color.DarkSlateGray;
            lblResolvedCount.Location = new Point(50, 50);
            lblResolvedCount.Name = "lblResolvedCount";
            lblResolvedCount.Size = new Size(84, 65);
            lblResolvedCount.TabIndex = 1;
            lblResolvedCount.Text = "42";
            // 
            // lblResolvedTickets
            // 
            lblResolvedTickets.AutoSize = true;
            lblResolvedTickets.ForeColor = Color.DimGray;
            lblResolvedTickets.Location = new Point(33, 9);
            lblResolvedTickets.Name = "lblResolvedTickets";
            lblResolvedTickets.Size = new Size(141, 25);
            lblResolvedTickets.TabIndex = 0;
            lblResolvedTickets.Text = "Resolved Tickets";
            // 
            // pnlUrgentTickets
            // 
            pnlUrgentTickets.BackColor = Color.White;
            pnlUrgentTickets.BorderStyle = BorderStyle.FixedSingle;
            pnlUrgentTickets.Controls.Add(lblUrgentCount);
            pnlUrgentTickets.Controls.Add(lblUrgentTickets);
            pnlUrgentTickets.Location = new Point(721, 100);
            pnlUrgentTickets.Name = "pnlUrgentTickets";
            pnlUrgentTickets.Size = new Size(210, 130);
            pnlUrgentTickets.TabIndex = 5;
            // 
            // lblUrgentCount
            // 
            lblUrgentCount.AutoSize = true;
            lblUrgentCount.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUrgentCount.ForeColor = Color.DarkSlateGray;
            lblUrgentCount.Location = new Point(63, 50);
            lblUrgentCount.Name = "lblUrgentCount";
            lblUrgentCount.Size = new Size(56, 65);
            lblUrgentCount.TabIndex = 1;
            lblUrgentCount.Text = "3";
            // 
            // lblUrgentTickets
            // 
            lblUrgentTickets.AutoSize = true;
            lblUrgentTickets.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUrgentTickets.ForeColor = Color.DimGray;
            lblUrgentTickets.Location = new Point(37, 0);
            lblUrgentTickets.Name = "lblUrgentTickets";
            lblUrgentTickets.Size = new Size(137, 28);
            lblUrgentTickets.TabIndex = 0;
            lblUrgentTickets.Text = "Urgent Tickets";
            // 
            // lblRecentTickets
            // 
            lblRecentTickets.AutoSize = true;
            lblRecentTickets.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentTickets.ForeColor = Color.DarkSlateGray;
            lblRecentTickets.Location = new Point(582, 292);
            lblRecentTickets.Name = "lblRecentTickets";
            lblRecentTickets.Size = new Size(233, 45);
            lblRecentTickets.TabIndex = 6;
            lblRecentTickets.Text = "Recent Tickets";
            // 
            // dgvRecentTickets
            // 
            dgvRecentTickets.AllowUserToAddRows = false;
            dgvRecentTickets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentTickets.BackgroundColor = Color.White;
            dgvRecentTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecentTickets.Columns.AddRange(new DataGridViewColumn[] { TicketID, Subject, Priority, Status, AssignedTo });
            dgvRecentTickets.Location = new Point(280, 375);
            dgvRecentTickets.Name = "dgvRecentTickets";
            dgvRecentTickets.ReadOnly = true;
            dgvRecentTickets.RowHeadersVisible = false;
            dgvRecentTickets.RowHeadersWidth = 62;
            dgvRecentTickets.Size = new Size(850, 273);
            dgvRecentTickets.TabIndex = 7;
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
            // DashboardForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1178, 694);
            Controls.Add(dgvRecentTickets);
            Controls.Add(lblRecentTickets);
            Controls.Add(pnlUrgentTickets);
            Controls.Add(pnlResolvedTickets);
            Controls.Add(pnlPendingTickets);
            Controls.Add(pnlOpenTickets);
            Controls.Add(lblDashboardHeading);
            Controls.Add(pnlSidebar);
            Name = "DashboardForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SupportDesk | Dashboard";
            pnlSidebar.ResumeLayout(false);
            pnlSidebar.PerformLayout();
            pnlOpenTickets.ResumeLayout(false);
            pnlOpenTickets.PerformLayout();
            pnlPendingTickets.ResumeLayout(false);
            pnlPendingTickets.PerformLayout();
            pnlResolvedTickets.ResumeLayout(false);
            pnlResolvedTickets.PerformLayout();
            pnlUrgentTickets.ResumeLayout(false);
            pnlUrgentTickets.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecentTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlSidebar;
        private Label LbLAppTitle;
        private Button btnTickets;
        private Button btnDashboard;
        private Button btnReports;
        private Button btnTechnicians;
        private Label lblDashboardHeading;
        private Panel pnlOpenTickets;
        private Label lblOpenTickets;
        private Label lblOpenCount;
        private Panel pnlPendingTickets;
        private Label lblPendingTickets;
        private Panel pnlResolvedTickets;
        private Panel pnlUrgentTickets;
        private Label lblPendingCount;
        private Label lblResolvedCount;
        private Label lblResolvedTickets;
        private Label lblUrgentCount;
        private Label lblUrgentTickets;
        private Label lblRecentTickets;
        private DataGridView dgvRecentTickets;
        private DataGridViewTextBoxColumn TicketID;
        private DataGridViewTextBoxColumn Subject;
        private DataGridViewTextBoxColumn Priority;
        private DataGridViewTextBoxColumn Status;
        private DataGridViewTextBoxColumn AssignedTo;
    }
}
