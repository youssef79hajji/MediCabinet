namespace MediCabinet.UserControls
{
    partial class UcJourCalendrier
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
            components = new System.ComponentModel.Container();
            toolTip = new System.Windows.Forms.ToolTip(components);
            lblNumero = new System.Windows.Forms.Label();
            pnlAujourdhui = new Guna.UI2.WinForms.Guna2Panel();
            lblNumeroAujourdhui = new System.Windows.Forms.Label();
            flpChips = new System.Windows.Forms.FlowLayoutPanel();
            btnChip1 = new Guna.UI2.WinForms.Guna2Button();
            btnChip2 = new Guna.UI2.WinForms.Guna2Button();
            btnChip3 = new Guna.UI2.WinForms.Guna2Button();
            pnlAujourdhui.SuspendLayout();
            flpChips.SuspendLayout();
            SuspendLayout();
            // 
            // lblNumero
            // 
            lblNumero.BackColor = System.Drawing.Color.Transparent;
            lblNumero.Font = new System.Drawing.Font("Poppins Light", 9F);
            lblNumero.ForeColor = System.Drawing.Color.FromArgb(21, 37, 46);
            lblNumero.Cursor = System.Windows.Forms.Cursors.Hand;
            lblNumero.Location = new System.Drawing.Point(4, 4);
            lblNumero.Name = "lblNumero";
            lblNumero.Size = new System.Drawing.Size(44, 28);
            lblNumero.TabIndex = 0;
            lblNumero.Text = "01";
            lblNumero.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            lblNumero.Click += Jour_Click;
            // 
            // pnlAujourdhui
            // 
            pnlAujourdhui.BackColor = System.Drawing.Color.Transparent;
            pnlAujourdhui.BorderRadius = 14;
            pnlAujourdhui.Controls.Add(lblNumeroAujourdhui);
            pnlAujourdhui.FillColor = System.Drawing.Color.FromArgb(14, 110, 128);
            pnlAujourdhui.Cursor = System.Windows.Forms.Cursors.Hand;
            pnlAujourdhui.Location = new System.Drawing.Point(4, 4);
            pnlAujourdhui.Name = "pnlAujourdhui";
            pnlAujourdhui.Size = new System.Drawing.Size(36, 28);
            pnlAujourdhui.TabIndex = 1;
            pnlAujourdhui.Visible = false;
            pnlAujourdhui.Click += Jour_Click;
            // 
            // lblNumeroAujourdhui
            // 
            lblNumeroAujourdhui.BackColor = System.Drawing.Color.Transparent;
            lblNumeroAujourdhui.Font = new System.Drawing.Font("Poppins Light", 8.5F, System.Drawing.FontStyle.Bold);
            lblNumeroAujourdhui.ForeColor = System.Drawing.Color.White;
            lblNumeroAujourdhui.Cursor = System.Windows.Forms.Cursors.Hand;
            lblNumeroAujourdhui.Dock = System.Windows.Forms.DockStyle.Fill;
            lblNumeroAujourdhui.Name = "lblNumeroAujourdhui";
            lblNumeroAujourdhui.TabIndex = 0;
            lblNumeroAujourdhui.Text = "17";
            lblNumeroAujourdhui.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            lblNumeroAujourdhui.Click += Jour_Click;
            // 
            // flpChips
            // 
            flpChips.BackColor = System.Drawing.Color.Transparent;
            flpChips.Controls.Add(btnChip1);
            flpChips.Controls.Add(btnChip2);
            flpChips.Controls.Add(btnChip3);
            flpChips.FlowDirection = System.Windows.Forms.FlowDirection.LeftToRight;
            flpChips.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            flpChips.Cursor = System.Windows.Forms.Cursors.Hand;
            flpChips.Location = new System.Drawing.Point(2, 34);
            flpChips.Name = "flpChips";
            flpChips.Size = new System.Drawing.Size(88, 50);
            flpChips.TabIndex = 2;
            flpChips.Click += Jour_Click;
            // 
            // btnChip1
            // 
            btnChip1.BackColor = System.Drawing.Color.Transparent;
            btnChip1.BorderRadius = 6;
            btnChip1.DisabledState.FillColor = System.Drawing.Color.FromArgb(196, 226, 234);
            btnChip1.DisabledState.ForeColor = System.Drawing.Color.White;
            btnChip1.FillColor = System.Drawing.Color.FromArgb(54, 148, 179);
            btnChip1.Font = new System.Drawing.Font("Poppins Light", 6F);
            btnChip1.ForeColor = System.Drawing.Color.White;
            btnChip1.HoverState.FillColor = System.Drawing.Color.FromArgb(14, 110, 128);
            btnChip1.HoverState.ForeColor = System.Drawing.Color.White;
            btnChip1.Cursor = System.Windows.Forms.Cursors.Hand;
            btnChip1.Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
            btnChip1.Name = "btnChip1";
            btnChip1.Size = new System.Drawing.Size(41, 22);
            btnChip1.TabIndex = 0;
            btnChip1.Text = "09";
            btnChip1.Click += Jour_Click;
            // 
            // btnChip2
            // 
            btnChip2.BackColor = System.Drawing.Color.Transparent;
            btnChip2.BorderRadius = 6;
            btnChip2.DisabledState.FillColor = System.Drawing.Color.FromArgb(196, 226, 234);
            btnChip2.DisabledState.ForeColor = System.Drawing.Color.White;
            btnChip2.FillColor = System.Drawing.Color.FromArgb(54, 148, 179);
            btnChip2.Font = new System.Drawing.Font("Poppins Light", 6F);
            btnChip2.ForeColor = System.Drawing.Color.White;
            btnChip2.HoverState.FillColor = System.Drawing.Color.FromArgb(14, 110, 128);
            btnChip2.HoverState.ForeColor = System.Drawing.Color.White;
            btnChip2.Cursor = System.Windows.Forms.Cursors.Hand;
            btnChip2.Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
            btnChip2.Name = "btnChip2";
            btnChip2.Size = new System.Drawing.Size(41, 22);
            btnChip2.TabIndex = 1;
            btnChip2.Text = "10";
            btnChip2.Click += Jour_Click;
            // 
            // btnChip3
            // 
            btnChip3.BackColor = System.Drawing.Color.Transparent;
            btnChip3.BorderRadius = 6;
            btnChip3.DisabledState.FillColor = System.Drawing.Color.FromArgb(196, 226, 234);
            btnChip3.DisabledState.ForeColor = System.Drawing.Color.White;
            btnChip3.FillColor = System.Drawing.Color.FromArgb(54, 148, 179);
            btnChip3.Font = new System.Drawing.Font("Poppins Light", 6F);
            btnChip3.ForeColor = System.Drawing.Color.White;
            btnChip3.HoverState.FillColor = System.Drawing.Color.FromArgb(14, 110, 128);
            btnChip3.HoverState.ForeColor = System.Drawing.Color.White;
            btnChip3.Cursor = System.Windows.Forms.Cursors.Hand;
            btnChip3.Margin = new System.Windows.Forms.Padding(1, 1, 1, 1);
            btnChip3.Name = "btnChip3";
            btnChip3.Size = new System.Drawing.Size(41, 22);
            btnChip3.TabIndex = 2;
            btnChip3.Text = "+2";
            btnChip3.Click += Jour_Click;
            // 
            // UcJourCalendrier
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(144F, 144F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            BackColor = System.Drawing.Color.White;
            Controls.Add(flpChips);
            Controls.Add(pnlAujourdhui);
            Controls.Add(lblNumero);
            Font = new System.Drawing.Font("Poppins Light", 8F);
            Margin = new System.Windows.Forms.Padding(0);
            Name = "UcJourCalendrier";
            Size = new System.Drawing.Size(92, 86);
            Click += Jour_Click;
            flpChips.ResumeLayout(false);
            flpChips.PerformLayout();
            pnlAujourdhui.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.Label lblNumero;
        private Guna.UI2.WinForms.Guna2Panel pnlAujourdhui;
        private System.Windows.Forms.Label lblNumeroAujourdhui;
        private System.Windows.Forms.FlowLayoutPanel flpChips;
        private Guna.UI2.WinForms.Guna2Button btnChip1;
        private Guna.UI2.WinForms.Guna2Button btnChip2;
        private Guna.UI2.WinForms.Guna2Button btnChip3;
    }
}
