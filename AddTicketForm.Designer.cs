namespace SupportDesk
{
    partial class AddTicketForm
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
            lblSubject = new Label();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblPriority = new Label();
            cmbPriority = new ComboBox();
            lblAssignedTechnician = new Label();
            cmbAssignedTechnician = new ComboBox();
            btnSaveTicket = new Button();
            btnCancelTicket = new Button();
            txtSubject = new TextBox();
            SuspendLayout();
            // 
            // lblSubject
            // 
            lblSubject.AutoSize = true;
            lblSubject.BackColor = Color.Transparent;
            lblSubject.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSubject.ForeColor = Color.DarkSlateGray;
            lblSubject.Location = new Point(12, 9);
            lblSubject.Name = "lblSubject";
            lblSubject.Size = new Size(146, 28);
            lblSubject.TabIndex = 0;
            lblSubject.Text = "Ticket Subject";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.DarkSlateGray;
            lblDescription.Location = new Point(12, 98);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(121, 28);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.BackColor = Color.White;
            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.ForeColor = Color.Black;
            txtDescription.Location = new Point(12, 143);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(750, 100);
            txtDescription.TabIndex = 2;
            // 
            // lblPriority
            // 
            lblPriority.AutoSize = true;
            lblPriority.BackColor = Color.Transparent;
            lblPriority.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPriority.ForeColor = Color.DarkSlateGray;
            lblPriority.Location = new Point(282, 271);
            lblPriority.Name = "lblPriority";
            lblPriority.Size = new Size(83, 28);
            lblPriority.TabIndex = 3;
            lblPriority.Text = "Priority";
            // 
            // cmbPriority
            // 
            cmbPriority.BackColor = Color.White;
            cmbPriority.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPriority.ForeColor = Color.Black;
            cmbPriority.FormattingEnabled = true;
            cmbPriority.Items.AddRange(new object[] { "Low", "Medium", "High" });
            cmbPriority.Location = new Point(263, 315);
            cmbPriority.Name = "cmbPriority";
            cmbPriority.Size = new Size(182, 33);
            cmbPriority.TabIndex = 4;
            // 
            // lblAssignedTechnician
            // 
            lblAssignedTechnician.AutoSize = true;
            lblAssignedTechnician.BackColor = Color.Transparent;
            lblAssignedTechnician.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAssignedTechnician.ForeColor = Color.DarkSlateGray;
            lblAssignedTechnician.Location = new Point(12, 271);
            lblAssignedTechnician.Name = "lblAssignedTechnician";
            lblAssignedTechnician.Size = new Size(203, 28);
            lblAssignedTechnician.TabIndex = 5;
            lblAssignedTechnician.Text = "Assigned Technician";
            // 
            // cmbAssignedTechnician
            // 
            cmbAssignedTechnician.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAssignedTechnician.FormattingEnabled = true;
            cmbAssignedTechnician.Items.AddRange(new object[] { "John", "Sarah", "Fortunate" });
            cmbAssignedTechnician.Location = new Point(12, 315);
            cmbAssignedTechnician.Name = "cmbAssignedTechnician";
            cmbAssignedTechnician.Size = new Size(182, 33);
            cmbAssignedTechnician.TabIndex = 6;
            // 
            // btnSaveTicket
            // 
            btnSaveTicket.BackColor = Color.DarkSlateGray;
            btnSaveTicket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSaveTicket.ForeColor = Color.White;
            btnSaveTicket.Location = new Point(295, 477);
            btnSaveTicket.Name = "btnSaveTicket";
            btnSaveTicket.Size = new Size(150, 45);
            btnSaveTicket.TabIndex = 7;
            btnSaveTicket.Text = "Save Ticket";
            btnSaveTicket.UseVisualStyleBackColor = false;
            btnSaveTicket.Click += btnSaveTicket_Click;
            // 
            // btnCancelTicket
            // 
            btnCancelTicket.BackColor = Color.DimGray;
            btnCancelTicket.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancelTicket.ForeColor = Color.White;
            btnCancelTicket.Location = new Point(499, 477);
            btnCancelTicket.Name = "btnCancelTicket";
            btnCancelTicket.Size = new Size(150, 45);
            btnCancelTicket.TabIndex = 8;
            btnCancelTicket.Text = "Cancel";
            btnCancelTicket.UseVisualStyleBackColor = false;
            btnCancelTicket.Click += btnCancelTicket_Click;
            // 
            // txtSubject
            // 
            txtSubject.BackColor = Color.White;
            txtSubject.BorderStyle = BorderStyle.FixedSingle;
            txtSubject.ForeColor = Color.Black;
            txtSubject.Location = new Point(12, 49);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(750, 31);
            txtSubject.TabIndex = 9;
            // 
            // AddTicketForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(978, 594);
            Controls.Add(txtSubject);
            Controls.Add(btnCancelTicket);
            Controls.Add(btnSaveTicket);
            Controls.Add(cmbAssignedTechnician);
            Controls.Add(lblAssignedTechnician);
            Controls.Add(cmbPriority);
            Controls.Add(lblPriority);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(lblSubject);
            Name = "AddTicketForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SupportDesk | Add New Ticket";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblSubject;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblPriority;
        private ComboBox cmbPriority;
        private Label lblAssignedTechnician;
        private ComboBox cmbAssignedTechnician;
        private Button btnSaveTicket;
        private Button btnCancelTicket;
        private TextBox txtSubject;
    }
}