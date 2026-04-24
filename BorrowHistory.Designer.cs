
namespace LIBRARY_MANAGEMENT_SYSTEM
{
    partial class BorrowHistory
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
            this.lblNameBH = new System.Windows.Forms.Label();
            this.dgvBH = new System.Windows.Forms.DataGridView();
            this.txtNameBH = new System.Windows.Forms.TextBox();
            this.lblBH = new System.Windows.Forms.Label();
            this.btnExitBH = new System.Windows.Forms.Button();
            this.lblEnrollBH = new System.Windows.Forms.Label();
            this.txtEnrollBH = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBH)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNameBH
            // 
            this.lblNameBH.AutoSize = true;
            this.lblNameBH.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameBH.ForeColor = System.Drawing.Color.Maroon;
            this.lblNameBH.Location = new System.Drawing.Point(57, 89);
            this.lblNameBH.Name = "lblNameBH";
            this.lblNameBH.Size = new System.Drawing.Size(84, 29);
            this.lblNameBH.TabIndex = 0;
            this.lblNameBH.Text = "Name:";
            // 
            // dgvBH
            // 
            this.dgvBH.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvBH.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBH.BackgroundColor = System.Drawing.Color.RosyBrown;
            this.dgvBH.ColumnHeadersHeight = 29;
            this.dgvBH.Location = new System.Drawing.Point(0, 200);
            this.dgvBH.Name = "dgvBH";
            this.dgvBH.RowHeadersWidth = 51;
            this.dgvBH.Size = new System.Drawing.Size(1065, 300);
            this.dgvBH.TabIndex = 2;
            // 
            // txtNameBH
            // 
            this.txtNameBH.BackColor = System.Drawing.SystemColors.MenuBar;
            this.txtNameBH.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNameBH.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtNameBH.Location = new System.Drawing.Point(147, 86);
            this.txtNameBH.Name = "txtNameBH";
            this.txtNameBH.Size = new System.Drawing.Size(221, 35);
            this.txtNameBH.TabIndex = 3;
            // 
            // lblBH
            // 
            this.lblBH.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblBH.AutoSize = true;
            this.lblBH.Font = new System.Drawing.Font("Verdana", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBH.ForeColor = System.Drawing.Color.Sienna;
            this.lblBH.Location = new System.Drawing.Point(414, 9);
            this.lblBH.Name = "lblBH";
            this.lblBH.Size = new System.Drawing.Size(260, 35);
            this.lblBH.TabIndex = 5;
            this.lblBH.Text = "Borrow History";
            // 
            // btnExitBH
            // 
            this.btnExitBH.BackColor = System.Drawing.Color.SandyBrown;
            this.btnExitBH.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExitBH.Location = new System.Drawing.Point(863, 506);
            this.btnExitBH.Name = "btnExitBH";
            this.btnExitBH.Size = new System.Drawing.Size(192, 39);
            this.btnExitBH.TabIndex = 6;
            this.btnExitBH.Text = "Exit";
            this.btnExitBH.UseVisualStyleBackColor = false;
            this.btnExitBH.Click += new System.EventHandler(this.btnExitBH_Click);
            // 
            // lblEnrollBH
            // 
            this.lblEnrollBH.AutoSize = true;
            this.lblEnrollBH.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnrollBH.ForeColor = System.Drawing.Color.Maroon;
            this.lblEnrollBH.Location = new System.Drawing.Point(568, 92);
            this.lblEnrollBH.Name = "lblEnrollBH";
            this.lblEnrollBH.Size = new System.Drawing.Size(82, 29);
            this.lblEnrollBH.TabIndex = 7;
            this.lblEnrollBH.Text = "Enroll:";
            // 
            // txtEnrollBH
            // 
            this.txtEnrollBH.BackColor = System.Drawing.SystemColors.MenuBar;
            this.txtEnrollBH.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEnrollBH.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.txtEnrollBH.Location = new System.Drawing.Point(671, 83);
            this.txtEnrollBH.Name = "txtEnrollBH";
            this.txtEnrollBH.Size = new System.Drawing.Size(291, 35);
            this.txtEnrollBH.TabIndex = 8;
            // 
            // BorrowHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(1067, 557);
            this.Controls.Add(this.txtEnrollBH);
            this.Controls.Add(this.lblEnrollBH);
            this.Controls.Add(this.btnExitBH);
            this.Controls.Add(this.lblBH);
            this.Controls.Add(this.txtNameBH);
            this.Controls.Add(this.dgvBH);
            this.Controls.Add(this.lblNameBH);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "BorrowHistory";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "BorrowHistory";
            this.Load += new System.EventHandler(this.BorrowHistory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBH)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNameBH;
        private System.Windows.Forms.DataGridView dgvBH;
        private System.Windows.Forms.TextBox txtNameBH;
        private System.Windows.Forms.Label lblBH;
        private System.Windows.Forms.Button btnExitBH;
        private System.Windows.Forms.Label lblEnrollBH;
        private System.Windows.Forms.TextBox txtEnrollBH;
    }
}