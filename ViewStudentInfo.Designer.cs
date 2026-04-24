
namespace LIBRARY_MANAGEMENT_SYSTEM
{
    partial class ViewStudentInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewStudentInfo));
            this.dgvViewStudent = new System.Windows.Forms.DataGridView();
            this.lblNameViewStudentInfo = new System.Windows.Forms.Label();
            this.txtSearchViewStudent = new System.Windows.Forms.TextBox();
            this.btnRefreshViewStudent = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.txtStudentNameAS = new System.Windows.Forms.TextBox();
            this.lblEnrollNoAS = new System.Windows.Forms.Label();
            this.lblPhoneNumberAS = new System.Windows.Forms.Label();
            this.lblEmailAS = new System.Windows.Forms.Label();
            this.lblAddressAS = new System.Windows.Forms.Label();
            this.txtEnrollNoAS = new System.Windows.Forms.TextBox();
            this.txtPhoneNumberAS = new System.Windows.Forms.TextBox();
            this.txtEmailAS = new System.Windows.Forms.TextBox();
            this.txtAddressAS = new System.Windows.Forms.TextBox();
            this.lblStudentNameAS = new System.Windows.Forms.Label();
            this.btnUpdateViewStudent = new System.Windows.Forms.Button();
            this.btnRemoveViewStudent = new System.Windows.Forms.Button();
            this.btnCancelViewStudent = new System.Windows.Forms.Button();
            this.pnlURViewStudent = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDateOfBirth = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtPasswordAS = new System.Windows.Forms.MaskedTextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cmbGenderAS = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewStudent)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel1.SuspendLayout();
            this.pnlURViewStudent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvViewStudent
            // 
            this.dgvViewStudent.BackgroundColor = System.Drawing.Color.RosyBrown;
            this.dgvViewStudent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvViewStudent.Location = new System.Drawing.Point(1, 187);
            this.dgvViewStudent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvViewStudent.Name = "dgvViewStudent";
            this.dgvViewStudent.RowHeadersWidth = 62;
            this.dgvViewStudent.RowTemplate.Height = 28;
            this.dgvViewStudent.Size = new System.Drawing.Size(751, 239);
            this.dgvViewStudent.TabIndex = 7;
            this.dgvViewStudent.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvViewStudent_CellClick);
            // 
            // lblNameViewStudentInfo
            // 
            this.lblNameViewStudentInfo.AutoSize = true;
            this.lblNameViewStudentInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameViewStudentInfo.Location = new System.Drawing.Point(145, 8);
            this.lblNameViewStudentInfo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblNameViewStudentInfo.Name = "lblNameViewStudentInfo";
            this.lblNameViewStudentInfo.Size = new System.Drawing.Size(55, 20);
            this.lblNameViewStudentInfo.TabIndex = 0;
            this.lblNameViewStudentInfo.Text = "Name";
            // 
            // txtSearchViewStudent
            // 
            this.txtSearchViewStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchViewStudent.Location = new System.Drawing.Point(243, 8);
            this.txtSearchViewStudent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtSearchViewStudent.Name = "txtSearchViewStudent";
            this.txtSearchViewStudent.Size = new System.Drawing.Size(215, 26);
            this.txtSearchViewStudent.TabIndex = 1;
            this.txtSearchViewStudent.TextChanged += new System.EventHandler(this.txtSearchViewStudent_TextChanged);
            // 
            // btnRefreshViewStudent
            // 
            this.btnRefreshViewStudent.BackColor = System.Drawing.Color.Peru;
            this.btnRefreshViewStudent.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRefreshViewStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRefreshViewStudent.Location = new System.Drawing.Point(479, 4);
            this.btnRefreshViewStudent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRefreshViewStudent.Name = "btnRefreshViewStudent";
            this.btnRefreshViewStudent.Size = new System.Drawing.Size(103, 28);
            this.btnRefreshViewStudent.TabIndex = 2;
            this.btnRefreshViewStudent.Text = "Refresh";
            this.btnRefreshViewStudent.UseVisualStyleBackColor = false;
            this.btnRefreshViewStudent.Click += new System.EventHandler(this.btnRefreshViewStudent_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.btnRefreshViewStudent);
            this.panel2.Controls.Add(this.txtSearchViewStudent);
            this.panel2.Controls.Add(this.lblNameViewStudentInfo);
            this.panel2.Location = new System.Drawing.Point(1, 153);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(751, 34);
            this.panel2.TabIndex = 3;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(243, 4);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(214, 147);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(461, 81);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(288, 45);
            this.label1.TabIndex = 1;
            this.label1.Text = "please select any cell which rows informations you\r\nwant to update and remove and" +
    " then perform those \r\noperation if you want....";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.PeachPuff;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Location = new System.Drawing.Point(1, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(751, 151);
            this.panel1.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(17, 9);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(187, 60);
            this.label4.TabIndex = 2;
            this.label4.Text = "Welcome..\r\nN.B. If you want to do Update and\r\n Remove operation..\r\nThis is the pl" +
    "ace for you..\r\n";
            // 
            // txtStudentNameAS
            // 
            this.txtStudentNameAS.Font = new System.Drawing.Font("Book Antiqua", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStudentNameAS.Location = new System.Drawing.Point(150, 27);
            this.txtStudentNameAS.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtStudentNameAS.Name = "txtStudentNameAS";
            this.txtStudentNameAS.Size = new System.Drawing.Size(191, 22);
            this.txtStudentNameAS.TabIndex = 15;
            this.txtStudentNameAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblEnrollNoAS
            // 
            this.lblEnrollNoAS.AutoSize = true;
            this.lblEnrollNoAS.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnrollNoAS.Location = new System.Drawing.Point(17, 77);
            this.lblEnrollNoAS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEnrollNoAS.Name = "lblEnrollNoAS";
            this.lblEnrollNoAS.Size = new System.Drawing.Size(73, 20);
            this.lblEnrollNoAS.TabIndex = 16;
            this.lblEnrollNoAS.Text = "Enroll No";
            // 
            // lblPhoneNumberAS
            // 
            this.lblPhoneNumberAS.AutoSize = true;
            this.lblPhoneNumberAS.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhoneNumberAS.Location = new System.Drawing.Point(17, 127);
            this.lblPhoneNumberAS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPhoneNumberAS.Name = "lblPhoneNumberAS";
            this.lblPhoneNumberAS.Size = new System.Drawing.Size(115, 20);
            this.lblPhoneNumberAS.TabIndex = 17;
            this.lblPhoneNumberAS.Text = "Phone Number";
            // 
            // lblEmailAS
            // 
            this.lblEmailAS.AutoSize = true;
            this.lblEmailAS.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEmailAS.Location = new System.Drawing.Point(426, 32);
            this.lblEmailAS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblEmailAS.Name = "lblEmailAS";
            this.lblEmailAS.Size = new System.Drawing.Size(48, 20);
            this.lblEmailAS.TabIndex = 18;
            this.lblEmailAS.Text = "Email";
            // 
            // lblAddressAS
            // 
            this.lblAddressAS.AutoSize = true;
            this.lblAddressAS.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddressAS.Location = new System.Drawing.Point(426, 84);
            this.lblAddressAS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblAddressAS.Name = "lblAddressAS";
            this.lblAddressAS.Size = new System.Drawing.Size(68, 20);
            this.lblAddressAS.TabIndex = 19;
            this.lblAddressAS.Text = "Address";
            // 
            // txtEnrollNoAS
            // 
            this.txtEnrollNoAS.Font = new System.Drawing.Font("Book Antiqua", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEnrollNoAS.Location = new System.Drawing.Point(150, 75);
            this.txtEnrollNoAS.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEnrollNoAS.Name = "txtEnrollNoAS";
            this.txtEnrollNoAS.Size = new System.Drawing.Size(191, 22);
            this.txtEnrollNoAS.TabIndex = 20;
            this.txtEnrollNoAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtPhoneNumberAS
            // 
            this.txtPhoneNumberAS.Font = new System.Drawing.Font("Book Antiqua", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhoneNumberAS.Location = new System.Drawing.Point(150, 125);
            this.txtPhoneNumberAS.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtPhoneNumberAS.Name = "txtPhoneNumberAS";
            this.txtPhoneNumberAS.Size = new System.Drawing.Size(191, 22);
            this.txtPhoneNumberAS.TabIndex = 21;
            this.txtPhoneNumberAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtEmailAS
            // 
            this.txtEmailAS.Font = new System.Drawing.Font("Book Antiqua", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEmailAS.Location = new System.Drawing.Point(539, 27);
            this.txtEmailAS.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtEmailAS.Name = "txtEmailAS";
            this.txtEmailAS.Size = new System.Drawing.Size(191, 22);
            this.txtEmailAS.TabIndex = 22;
            this.txtEmailAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtAddressAS
            // 
            this.txtAddressAS.Font = new System.Drawing.Font("Book Antiqua", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddressAS.Location = new System.Drawing.Point(539, 79);
            this.txtAddressAS.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtAddressAS.Name = "txtAddressAS";
            this.txtAddressAS.Size = new System.Drawing.Size(191, 22);
            this.txtAddressAS.TabIndex = 23;
            this.txtAddressAS.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblStudentNameAS
            // 
            this.lblStudentNameAS.AutoSize = true;
            this.lblStudentNameAS.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStudentNameAS.Location = new System.Drawing.Point(17, 27);
            this.lblStudentNameAS.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStudentNameAS.Name = "lblStudentNameAS";
            this.lblStudentNameAS.Size = new System.Drawing.Size(112, 20);
            this.lblStudentNameAS.TabIndex = 24;
            this.lblStudentNameAS.Text = "Student Name";
            // 
            // btnUpdateViewStudent
            // 
            this.btnUpdateViewStudent.BackColor = System.Drawing.Color.Peru;
            this.btnUpdateViewStudent.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnUpdateViewStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateViewStudent.Location = new System.Drawing.Point(393, 193);
            this.btnUpdateViewStudent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnUpdateViewStudent.Name = "btnUpdateViewStudent";
            this.btnUpdateViewStudent.Size = new System.Drawing.Size(93, 33);
            this.btnUpdateViewStudent.TabIndex = 25;
            this.btnUpdateViewStudent.Text = "Update";
            this.btnUpdateViewStudent.UseVisualStyleBackColor = false;
            this.btnUpdateViewStudent.Click += new System.EventHandler(this.btnUpdateViewStudent_Click);
            // 
            // btnRemoveViewStudent
            // 
            this.btnRemoveViewStudent.BackColor = System.Drawing.Color.Peru;
            this.btnRemoveViewStudent.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRemoveViewStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoveViewStudent.Location = new System.Drawing.Point(515, 193);
            this.btnRemoveViewStudent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnRemoveViewStudent.Name = "btnRemoveViewStudent";
            this.btnRemoveViewStudent.Size = new System.Drawing.Size(93, 33);
            this.btnRemoveViewStudent.TabIndex = 26;
            this.btnRemoveViewStudent.Text = "Remove";
            this.btnRemoveViewStudent.UseVisualStyleBackColor = false;
            this.btnRemoveViewStudent.Click += new System.EventHandler(this.btnRemoveViewStudent_Click);
            // 
            // btnCancelViewStudent
            // 
            this.btnCancelViewStudent.BackColor = System.Drawing.Color.Peru;
            this.btnCancelViewStudent.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCancelViewStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancelViewStudent.Location = new System.Drawing.Point(637, 193);
            this.btnCancelViewStudent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btnCancelViewStudent.Name = "btnCancelViewStudent";
            this.btnCancelViewStudent.Size = new System.Drawing.Size(93, 33);
            this.btnCancelViewStudent.TabIndex = 27;
            this.btnCancelViewStudent.Text = "Cancel";
            this.btnCancelViewStudent.UseVisualStyleBackColor = false;
            this.btnCancelViewStudent.Click += new System.EventHandler(this.btnCancelViewStudent_Click);
            // 
            // pnlURViewStudent
            // 
            this.pnlURViewStudent.Controls.Add(this.cmbGenderAS);
            this.pnlURViewStudent.Controls.Add(this.label5);
            this.pnlURViewStudent.Controls.Add(this.txtDateOfBirth);
            this.pnlURViewStudent.Controls.Add(this.label3);
            this.pnlURViewStudent.Controls.Add(this.txtPasswordAS);
            this.pnlURViewStudent.Controls.Add(this.label2);
            this.pnlURViewStudent.Controls.Add(this.btnCancelViewStudent);
            this.pnlURViewStudent.Controls.Add(this.btnRemoveViewStudent);
            this.pnlURViewStudent.Controls.Add(this.btnUpdateViewStudent);
            this.pnlURViewStudent.Controls.Add(this.lblStudentNameAS);
            this.pnlURViewStudent.Controls.Add(this.txtAddressAS);
            this.pnlURViewStudent.Controls.Add(this.txtEmailAS);
            this.pnlURViewStudent.Controls.Add(this.txtPhoneNumberAS);
            this.pnlURViewStudent.Controls.Add(this.txtEnrollNoAS);
            this.pnlURViewStudent.Controls.Add(this.lblAddressAS);
            this.pnlURViewStudent.Controls.Add(this.lblEmailAS);
            this.pnlURViewStudent.Controls.Add(this.lblPhoneNumberAS);
            this.pnlURViewStudent.Controls.Add(this.lblEnrollNoAS);
            this.pnlURViewStudent.Controls.Add(this.txtStudentNameAS);
            this.pnlURViewStudent.Location = new System.Drawing.Point(1, 430);
            this.pnlURViewStudent.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.pnlURViewStudent.Name = "pnlURViewStudent";
            this.pnlURViewStudent.Size = new System.Drawing.Size(751, 255);
            this.pnlURViewStudent.TabIndex = 8;
            this.pnlURViewStudent.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlURViewStudent_Paint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(16, 216);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 20);
            this.label5.TabIndex = 35;
            this.label5.Text = "Gender";
            // 
            // txtDateOfBirth
            // 
            this.txtDateOfBirth.Location = new System.Drawing.Point(542, 135);
            this.txtDateOfBirth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtDateOfBirth.Name = "txtDateOfBirth";
            this.txtDateOfBirth.Size = new System.Drawing.Size(187, 20);
            this.txtDateOfBirth.TabIndex = 33;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(426, 142);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 20);
            this.label3.TabIndex = 32;
            this.label3.Text = "Date of Birth";
            // 
            // txtPasswordAS
            // 
            this.txtPasswordAS.Location = new System.Drawing.Point(149, 177);
            this.txtPasswordAS.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.txtPasswordAS.Name = "txtPasswordAS";
            this.txtPasswordAS.Size = new System.Drawing.Size(192, 20);
            this.txtPasswordAS.TabIndex = 31;
            this.txtPasswordAS.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.txtPasswordAS_MaskInputRejected);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(17, 180);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 20);
            this.label2.TabIndex = 30;
            this.label2.Text = "Password";
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(723, 235);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.Size = new System.Drawing.Size(8, 8);
            this.dataGridView1.TabIndex = 9;
            // 
            // cmbGenderAS
            // 
            this.cmbGenderAS.FormattingEnabled = true;
            this.cmbGenderAS.Items.AddRange(new object[] {
            "Male",
            "Female",
            "Others"});
            this.cmbGenderAS.Location = new System.Drawing.Point(150, 215);
            this.cmbGenderAS.Name = "cmbGenderAS";
            this.cmbGenderAS.Size = new System.Drawing.Size(191, 21);
            this.cmbGenderAS.TabIndex = 36;
            // 
            // ViewStudentInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.PeachPuff;
            this.ClientSize = new System.Drawing.Size(754, 685);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.pnlURViewStudent);
            this.Controls.Add(this.dgvViewStudent);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.Name = "ViewStudentInfo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ViewStudentInfo";
            this.Load += new System.EventHandler(this.ViewStudentInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvViewStudent)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.pnlURViewStudent.ResumeLayout(false);
            this.pnlURViewStudent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvViewStudent;
        private System.Windows.Forms.Label lblNameViewStudentInfo;
        private System.Windows.Forms.TextBox txtSearchViewStudent;
        private System.Windows.Forms.Button btnRefreshViewStudent;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtStudentNameAS;
        private System.Windows.Forms.Label lblEnrollNoAS;
        private System.Windows.Forms.Label lblPhoneNumberAS;
        private System.Windows.Forms.Label lblEmailAS;
        private System.Windows.Forms.Label lblAddressAS;
        private System.Windows.Forms.TextBox txtEnrollNoAS;
        private System.Windows.Forms.TextBox txtPhoneNumberAS;
        private System.Windows.Forms.TextBox txtEmailAS;
        private System.Windows.Forms.TextBox txtAddressAS;
        private System.Windows.Forms.Label lblStudentNameAS;
        private System.Windows.Forms.Button btnUpdateViewStudent;
        private System.Windows.Forms.Button btnRemoveViewStudent;
        private System.Windows.Forms.Button btnCancelViewStudent;
        private System.Windows.Forms.Panel pnlURViewStudent;
        private System.Windows.Forms.TextBox txtDateOfBirth;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MaskedTextBox txtPasswordAS;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbGenderAS;
    }
}