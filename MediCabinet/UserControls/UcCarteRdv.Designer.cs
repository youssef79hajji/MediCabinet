namespace MediCabinet.UserControls
{
    partial class UcCarteRdv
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pnlFond = new Guna.UI2.WinForms.Guna2Panel();
            lblPatient = new System.Windows.Forms.Label();
            lblHeure = new System.Windows.Forms.Label();
            lblDate = new System.Windows.Forms.Label();
            pnlFond.SuspendLayout();
            SuspendLayout();
            // 
            // pnlFond
            // 
            pnlFond.BackColor = System.Drawing.Color.Transparent;
            pnlFond.BorderRadius = 12;
            pnlFond.Controls.Add(lblDate);
            pnlFond.Controls.Add(lblHeure);
            pnlFond.Controls.Add(lblPatient);
            pnlFond.FillColor = System.Drawing.Color.FromArgb(243, 246, 249);
            pnlFond.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlFond.Name = "pnlFond";
            pnlFond.TabIndex = 0;
            // 
            // lblPatient
            // 
            lblPatient.AutoEllipsis = true;
            lblPatient.BackColor = System.Drawing.Color.Transparent;
            lblPatient.Font = new System.Drawing.Font("Poppins Light", 10F, System.Drawing.FontStyle.Bold);
            lblPatient.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblPatient.Location = new System.Drawing.Point(14, 8);
            lblPatient.Name = "lblPatient";
            lblPatient.Size = new System.Drawing.Size(190, 32);
            lblPatient.TabIndex = 0;
            lblPatient.Text = "M. Julien Lefèvre";
            // 
            // lblHeure
            // 
            lblHeure.BackColor = System.Drawing.Color.Transparent;
            lblHeure.Font = new System.Drawing.Font("Poppins Light", 8F);
            lblHeure.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblHeure.Location = new System.Drawing.Point(14, 44);
            lblHeure.Name = "lblHeure";
            lblHeure.Size = new System.Drawing.Size(116, 28);
            lblHeure.TabIndex = 1;
            lblHeure.Text = "10:00 - 10:30";
            // 
            // lblDate
            // 
            lblDate.BackColor = System.Drawing.Color.Transparent;
            lblDate.Font = new System.Drawing.Font("Poppins Light", 7F);
            lblDate.ForeColor = System.Drawing.Color.FromArgb(100, 116, 128);
            lblDate.Location = new System.Drawing.Point(128, 48);
            lblDate.Name = "lblDate";
            lblDate.Size = new System.Drawing.Size(76, 26);
            lblDate.TabIndex = 2;
            lblDate.Text = "17 déc.";
            lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // UcCarteRdv
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.White;
            Controls.Add(pnlFond);
            Font = new System.Drawing.Font("Poppins Light", 8F);
            Margin = new System.Windows.Forms.Padding(0);
            Name = "UcCarteRdv";
            Size = new System.Drawing.Size(214, 84);
            pnlFond.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlFond;
        private System.Windows.Forms.Label lblPatient;
        private System.Windows.Forms.Label lblHeure;
        private System.Windows.Forms.Label lblDate;
    }
}
