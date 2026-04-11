namespace StudentRegistrationApplication
{
    partial class frmStudentRegistration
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
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.maleRadio = new System.Windows.Forms.RadioButton();
			this.femaleRadio = new System.Windows.Forms.RadioButton();
			this.label3 = new System.Windows.Forms.Label();
			this.daySelect = new System.Windows.Forms.ComboBox();
			this.monthSelect = new System.Windows.Forms.ComboBox();
			this.yearSelect = new System.Windows.Forms.ComboBox();
			this.registerButton = new System.Windows.Forms.Button();
			this.label4 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.lastNameBox = new System.Windows.Forms.TextBox();
			this.firstNameBox = new System.Windows.Forms.TextBox();
			this.middleNameBox = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.programSelect = new System.Windows.Forms.ComboBox();
			this.studPicBox = new System.Windows.Forms.PictureBox();
			this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
			this.uploadImageButton = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.studPicBox)).BeginInit();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(25, 7);
			this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(222, 20);
			this.label1.TabIndex = 0;
			this.label1.Text = "Student Registration Form";
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(12, 178);
			this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(65, 17);
			this.label2.TabIndex = 4;
			this.label2.Text = "Gender *";
			// 
			// maleRadio
			// 
			this.maleRadio.AutoSize = true;
			this.maleRadio.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.maleRadio.Location = new System.Drawing.Point(76, 178);
			this.maleRadio.Margin = new System.Windows.Forms.Padding(2);
			this.maleRadio.Name = "maleRadio";
			this.maleRadio.Size = new System.Drawing.Size(56, 21);
			this.maleRadio.TabIndex = 5;
			this.maleRadio.TabStop = true;
			this.maleRadio.Text = "Male";
			this.maleRadio.UseVisualStyleBackColor = true;
			// 
			// femaleRadio
			// 
			this.femaleRadio.AutoSize = true;
			this.femaleRadio.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.femaleRadio.Location = new System.Drawing.Point(130, 178);
			this.femaleRadio.Margin = new System.Windows.Forms.Padding(2);
			this.femaleRadio.Name = "femaleRadio";
			this.femaleRadio.Size = new System.Drawing.Size(72, 21);
			this.femaleRadio.TabIndex = 6;
			this.femaleRadio.TabStop = true;
			this.femaleRadio.Text = "Female";
			this.femaleRadio.UseVisualStyleBackColor = true;
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(12, 200);
			this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(95, 17);
			this.label3.TabIndex = 7;
			this.label3.Text = "Date of birth *";
			// 
			// daySelect
			// 
			this.daySelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.daySelect.FormattingEnabled = true;
			this.daySelect.Location = new System.Drawing.Point(15, 219);
			this.daySelect.Margin = new System.Windows.Forms.Padding(2);
			this.daySelect.Name = "daySelect";
			this.daySelect.Size = new System.Drawing.Size(66, 25);
			this.daySelect.TabIndex = 8;
			this.daySelect.Text = "-Day-";
			// 
			// monthSelect
			// 
			this.monthSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.monthSelect.FormattingEnabled = true;
			this.monthSelect.Location = new System.Drawing.Point(81, 219);
			this.monthSelect.Margin = new System.Windows.Forms.Padding(2);
			this.monthSelect.Name = "monthSelect";
			this.monthSelect.Size = new System.Drawing.Size(66, 25);
			this.monthSelect.TabIndex = 9;
			this.monthSelect.Text = "-Month-";
			// 
			// yearSelect
			// 
			this.yearSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.yearSelect.FormattingEnabled = true;
			this.yearSelect.Location = new System.Drawing.Point(147, 219);
			this.yearSelect.Margin = new System.Windows.Forms.Padding(2);
			this.yearSelect.Name = "yearSelect";
			this.yearSelect.Size = new System.Drawing.Size(87, 25);
			this.yearSelect.TabIndex = 10;
			this.yearSelect.Text = "-Year-";
			// 
			// registerButton
			// 
			this.registerButton.BackColor = System.Drawing.Color.Crimson;
			this.registerButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.registerButton.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.registerButton.Location = new System.Drawing.Point(12, 295);
			this.registerButton.Margin = new System.Windows.Forms.Padding(2);
			this.registerButton.Name = "registerButton";
			this.registerButton.Size = new System.Drawing.Size(224, 44);
			this.registerButton.TabIndex = 11;
			this.registerButton.Text = "Register Student";
			this.registerButton.UseVisualStyleBackColor = false;
			this.registerButton.Click += new System.EventHandler(this.registerButton_Click);
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(12, 88);
			this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(83, 17);
			this.label4.TabIndex = 12;
			this.label4.Text = "First name *";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.Location = new System.Drawing.Point(12, 40);
			this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(83, 17);
			this.label5.TabIndex = 13;
			this.label5.Text = "Last name *";
			// 
			// label6
			// 
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.Location = new System.Drawing.Point(12, 135);
			this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(97, 17);
			this.label6.TabIndex = 14;
			this.label6.Text = "Middle name *";
			// 
			// lastNameBox
			// 
			this.lastNameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lastNameBox.Location = new System.Drawing.Point(15, 59);
			this.lastNameBox.Margin = new System.Windows.Forms.Padding(2);
			this.lastNameBox.Multiline = true;
			this.lastNameBox.Name = "lastNameBox";
			this.lastNameBox.Size = new System.Drawing.Size(222, 20);
			this.lastNameBox.TabIndex = 15;
			// 
			// firstNameBox
			// 
			this.firstNameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.firstNameBox.Location = new System.Drawing.Point(15, 107);
			this.firstNameBox.Margin = new System.Windows.Forms.Padding(2);
			this.firstNameBox.Multiline = true;
			this.firstNameBox.Name = "firstNameBox";
			this.firstNameBox.Size = new System.Drawing.Size(222, 20);
			this.firstNameBox.TabIndex = 16;
			// 
			// middleNameBox
			// 
			this.middleNameBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.middleNameBox.Location = new System.Drawing.Point(12, 154);
			this.middleNameBox.Margin = new System.Windows.Forms.Padding(2);
			this.middleNameBox.Multiline = true;
			this.middleNameBox.Name = "middleNameBox";
			this.middleNameBox.Size = new System.Drawing.Size(222, 20);
			this.middleNameBox.TabIndex = 17;
			// 
			// label7
			// 
			this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.Location = new System.Drawing.Point(12, 246);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(149, 31);
			this.label7.TabIndex = 0;
			this.label7.Text = "Program to apply*";
			// 
			// programSelect
			// 
			this.programSelect.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.programSelect.FormattingEnabled = true;
			this.programSelect.Location = new System.Drawing.Point(15, 266);
			this.programSelect.Name = "programSelect";
			this.programSelect.Size = new System.Drawing.Size(219, 24);
			this.programSelect.TabIndex = 18;
			this.programSelect.Text = "-Select program-";
			// 
			// studPicBox
			// 
			this.studPicBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.studPicBox.Location = new System.Drawing.Point(263, 40);
			this.studPicBox.Name = "studPicBox";
			this.studPicBox.Size = new System.Drawing.Size(177, 177);
			this.studPicBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
			this.studPicBox.TabIndex = 19;
			this.studPicBox.TabStop = false;
			this.studPicBox.Click += new System.EventHandler(this.studPicBox_Click);
			// 
			// openFileDialog1
			// 
			this.openFileDialog1.Filter = "Image Files|*.jpg;*.png;*.bmp";
			// 
			// uploadImageButton
			// 
			this.uploadImageButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.uploadImageButton.Location = new System.Drawing.Point(300, 223);
			this.uploadImageButton.Name = "uploadImageButton";
			this.uploadImageButton.Size = new System.Drawing.Size(104, 33);
			this.uploadImageButton.TabIndex = 20;
			this.uploadImageButton.Text = "Browse";
			this.uploadImageButton.UseVisualStyleBackColor = true;
			this.uploadImageButton.Click += new System.EventHandler(this.uploadImageButton_Click);
			// 
			// frmStudentRegistration
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(449, 354);
			this.Controls.Add(this.uploadImageButton);
			this.Controls.Add(this.studPicBox);
			this.Controls.Add(this.programSelect);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.middleNameBox);
			this.Controls.Add(this.firstNameBox);
			this.Controls.Add(this.lastNameBox);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.registerButton);
			this.Controls.Add(this.yearSelect);
			this.Controls.Add(this.monthSelect);
			this.Controls.Add(this.daySelect);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.femaleRadio);
			this.Controls.Add(this.maleRadio);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "frmStudentRegistration";
			this.Text = "Student Registration";
			this.Load += new System.EventHandler(this.frmStudentRegistration_Load);
			this.Click += new System.EventHandler(this.frmStudentRegistration_Load);
			((System.ComponentModel.ISupportInitialize)(this.studPicBox)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton maleRadio;
        private System.Windows.Forms.RadioButton femaleRadio;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox daySelect;
        private System.Windows.Forms.ComboBox monthSelect;
        private System.Windows.Forms.ComboBox yearSelect;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox lastNameBox;
        private System.Windows.Forms.TextBox firstNameBox;
        private System.Windows.Forms.TextBox middleNameBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox programSelect;
        private System.Windows.Forms.PictureBox studPicBox;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button uploadImageButton;
    }
}

