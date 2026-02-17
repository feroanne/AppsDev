namespace Project1
{
    partial class Form1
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
            this.lblname = new System.Windows.Forms.Label();
            this.lbladdress = new System.Windows.Forms.Label();
            this.lblbirthdate = new System.Windows.Forms.Label();
            this.lblgender = new System.Windows.Forms.Label();
            this.lblcivilstatus = new System.Windows.Forms.Label();
            this.lblfullname = new System.Windows.Forms.Label();
            this.txtname = new System.Windows.Forms.TextBox();
            this.txtaddress = new System.Windows.Forms.TextBox();
            this.dtpbirthdate = new System.Windows.Forms.DateTimePicker();
            this.cbogender = new System.Windows.Forms.ComboBox();
            this.cbocivilstatus = new System.Windows.Forms.ComboBox();
            this.lbldisplayfullname = new System.Windows.Forms.Label();
            this.btndisplay = new System.Windows.Forms.Button();
            this.btnclose = new System.Windows.Forms.Button();
            this.btnincreasewidth = new System.Windows.Forms.Button();
            this.btndecreasewidth = new System.Windows.Forms.Button();
            this.btncenterform = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblname
            // 
            this.lblname.AutoSize = true;
            this.lblname.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblname.ForeColor = System.Drawing.Color.Firebrick;
            this.lblname.Location = new System.Drawing.Point(21, 32);
            this.lblname.Name = "lblname";
            this.lblname.Size = new System.Drawing.Size(48, 18);
            this.lblname.TabIndex = 20;
            this.lblname.Text = "Name";
            this.lblname.Click += new System.EventHandler(this.label1_Click);
            // 
            // lbladdress
            // 
            this.lbladdress.AutoSize = true;
            this.lbladdress.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbladdress.ForeColor = System.Drawing.Color.ForestGreen;
            this.lbladdress.Location = new System.Drawing.Point(21, 70);
            this.lbladdress.Name = "lbladdress";
            this.lbladdress.Size = new System.Drawing.Size(66, 18);
            this.lbladdress.TabIndex = 21;
            this.lbladdress.Text = "Address";
            this.lbladdress.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblbirthdate
            // 
            this.lblbirthdate.AutoSize = true;
            this.lblbirthdate.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbirthdate.ForeColor = System.Drawing.Color.DarkCyan;
            this.lblbirthdate.Location = new System.Drawing.Point(21, 109);
            this.lblbirthdate.Name = "lblbirthdate";
            this.lblbirthdate.Size = new System.Drawing.Size(74, 18);
            this.lblbirthdate.TabIndex = 22;
            this.lblbirthdate.Text = "Birthdate";
            this.lblbirthdate.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblgender
            // 
            this.lblgender.AutoSize = true;
            this.lblgender.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblgender.ForeColor = System.Drawing.Color.MediumBlue;
            this.lblgender.Location = new System.Drawing.Point(21, 149);
            this.lblgender.Name = "lblgender";
            this.lblgender.Size = new System.Drawing.Size(62, 18);
            this.lblgender.TabIndex = 23;
            this.lblgender.Text = "Gender";
            this.lblgender.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblcivilstatus
            // 
            this.lblcivilstatus.AutoSize = true;
            this.lblcivilstatus.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcivilstatus.ForeColor = System.Drawing.Color.Purple;
            this.lblcivilstatus.Location = new System.Drawing.Point(21, 189);
            this.lblcivilstatus.Name = "lblcivilstatus";
            this.lblcivilstatus.Size = new System.Drawing.Size(89, 18);
            this.lblcivilstatus.TabIndex = 24;
            this.lblcivilstatus.Text = "Civil Status";
            this.lblcivilstatus.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblfullname
            // 
            this.lblfullname.AutoSize = true;
            this.lblfullname.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfullname.ForeColor = System.Drawing.Color.Red;
            this.lblfullname.Location = new System.Drawing.Point(21, 231);
            this.lblfullname.Name = "lblfullname";
            this.lblfullname.Size = new System.Drawing.Size(78, 18);
            this.lblfullname.TabIndex = 25;
            this.lblfullname.Text = "Full Name";
            this.lblfullname.Click += new System.EventHandler(this.label1_Click);
            // 
            // txtname
            // 
            this.txtname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtname.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtname.Location = new System.Drawing.Point(118, 29);
            this.txtname.Name = "txtname";
            this.txtname.Size = new System.Drawing.Size(270, 25);
            this.txtname.TabIndex = 1;
            // 
            // txtaddress
            // 
            this.txtaddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtaddress.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtaddress.Location = new System.Drawing.Point(118, 63);
            this.txtaddress.Name = "txtaddress";
            this.txtaddress.Size = new System.Drawing.Size(270, 25);
            this.txtaddress.TabIndex = 2;
            // 
            // dtpbirthdate
            // 
            this.dtpbirthdate.CalendarFont = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpbirthdate.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpbirthdate.Location = new System.Drawing.Point(118, 106);
            this.dtpbirthdate.Name = "dtpbirthdate";
            this.dtpbirthdate.Size = new System.Drawing.Size(270, 25);
            this.dtpbirthdate.TabIndex = 3;
            // 
            // cbogender
            // 
            this.cbogender.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbogender.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbogender.FormattingEnabled = true;
            this.cbogender.Items.AddRange(new object[] {
            "<< Select Gender >>",
            "Male",
            "Female"});
            this.cbogender.Location = new System.Drawing.Point(118, 146);
            this.cbogender.Name = "cbogender";
            this.cbogender.Size = new System.Drawing.Size(270, 25);
            this.cbogender.TabIndex = 4;
            // 
            // cbocivilstatus
            // 
            this.cbocivilstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbocivilstatus.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbocivilstatus.FormattingEnabled = true;
            this.cbocivilstatus.Items.AddRange(new object[] {
            "<< Select Civil Status >>",
            "Single",
            "Married",
            "Widowed",
            "Divorced"});
            this.cbocivilstatus.Location = new System.Drawing.Point(118, 181);
            this.cbocivilstatus.Name = "cbocivilstatus";
            this.cbocivilstatus.Size = new System.Drawing.Size(270, 25);
            this.cbocivilstatus.TabIndex = 5;
            // 
            // lbldisplayfullname
            // 
            this.lbldisplayfullname.BackColor = System.Drawing.SystemColors.GrayText;
            this.lbldisplayfullname.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldisplayfullname.Location = new System.Drawing.Point(118, 224);
            this.lbldisplayfullname.Name = "lbldisplayfullname";
            this.lbldisplayfullname.Size = new System.Drawing.Size(270, 31);
            this.lbldisplayfullname.TabIndex = 7;
            this.lbldisplayfullname.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btndisplay
            // 
            this.btndisplay.BackColor = System.Drawing.Color.Red;
            this.btndisplay.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndisplay.ForeColor = System.Drawing.Color.White;
            this.btndisplay.Location = new System.Drawing.Point(51, 282);
            this.btndisplay.Name = "btndisplay";
            this.btndisplay.Size = new System.Drawing.Size(124, 59);
            this.btndisplay.TabIndex = 7;
            this.btndisplay.Text = "DISPLAY";
            this.btndisplay.UseVisualStyleBackColor = false;
            this.btndisplay.Click += new System.EventHandler(this.btndisplay_Click);
            // 
            // btnclose
            // 
            this.btnclose.BackColor = System.Drawing.Color.Yellow;
            this.btnclose.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclose.ForeColor = System.Drawing.Color.Black;
            this.btnclose.Location = new System.Drawing.Point(213, 282);
            this.btnclose.Name = "btnclose";
            this.btnclose.Size = new System.Drawing.Size(124, 59);
            this.btnclose.TabIndex = 8;
            this.btnclose.Text = "CLOSE";
            this.btnclose.UseVisualStyleBackColor = false;
            this.btnclose.Click += new System.EventHandler(this.btnclose_Click);
            // 
            // btnincreasewidth
            // 
            this.btnincreasewidth.BackColor = System.Drawing.Color.DarkOliveGreen;
            this.btnincreasewidth.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnincreasewidth.ForeColor = System.Drawing.Color.White;
            this.btnincreasewidth.Location = new System.Drawing.Point(51, 358);
            this.btnincreasewidth.Name = "btnincreasewidth";
            this.btnincreasewidth.Size = new System.Drawing.Size(124, 96);
            this.btnincreasewidth.TabIndex = 9;
            this.btnincreasewidth.Text = "INCREASE FORM WIDTH";
            this.btnincreasewidth.UseVisualStyleBackColor = false;
            this.btnincreasewidth.Click += new System.EventHandler(this.btnincreasewidth_Click);
            // 
            // btndecreasewidth
            // 
            this.btndecreasewidth.BackColor = System.Drawing.Color.RoyalBlue;
            this.btndecreasewidth.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndecreasewidth.ForeColor = System.Drawing.Color.White;
            this.btndecreasewidth.Location = new System.Drawing.Point(213, 358);
            this.btndecreasewidth.Name = "btndecreasewidth";
            this.btndecreasewidth.Size = new System.Drawing.Size(124, 96);
            this.btndecreasewidth.TabIndex = 10;
            this.btndecreasewidth.Text = "DECREASE FORM WIDTH";
            this.btndecreasewidth.UseVisualStyleBackColor = false;
            this.btndecreasewidth.Click += new System.EventHandler(this.btndecreasewidth_Click);
            // 
            // btncenterform
            // 
            this.btncenterform.BackColor = System.Drawing.Color.Purple;
            this.btncenterform.Font = new System.Drawing.Font("Arial", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btncenterform.ForeColor = System.Drawing.Color.White;
            this.btncenterform.Location = new System.Drawing.Point(51, 470);
            this.btncenterform.Name = "btncenterform";
            this.btncenterform.Size = new System.Drawing.Size(124, 96);
            this.btncenterform.TabIndex = 11;
            this.btncenterform.Text = "CENTER FORM";
            this.btncenterform.UseVisualStyleBackColor = false;
            this.btncenterform.Click += new System.EventHandler(this.btncenterform_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(626, 621);
            this.Controls.Add(this.btnclose);
            this.Controls.Add(this.btndecreasewidth);
            this.Controls.Add(this.btncenterform);
            this.Controls.Add(this.btnincreasewidth);
            this.Controls.Add(this.btndisplay);
            this.Controls.Add(this.lbldisplayfullname);
            this.Controls.Add(this.cbocivilstatus);
            this.Controls.Add(this.cbogender);
            this.Controls.Add(this.dtpbirthdate);
            this.Controls.Add(this.txtaddress);
            this.Controls.Add(this.txtname);
            this.Controls.Add(this.lblfullname);
            this.Controls.Add(this.lblcivilstatus);
            this.Controls.Add(this.lblgender);
            this.Controls.Add(this.lblbirthdate);
            this.Controls.Add(this.lbladdress);
            this.Controls.Add(this.lblname);
            this.ForeColor = System.Drawing.Color.White;
            this.Name = "Form1";
            this.Text = "PERSON INFORMATION ENTRY";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblname;
        private System.Windows.Forms.Label lbladdress;
        private System.Windows.Forms.Label lblbirthdate;
        private System.Windows.Forms.Label lblgender;
        private System.Windows.Forms.Label lblcivilstatus;
        private System.Windows.Forms.Label lblfullname;
        private System.Windows.Forms.TextBox txtname;
        private System.Windows.Forms.TextBox txtaddress;
        private System.Windows.Forms.DateTimePicker dtpbirthdate;
        private System.Windows.Forms.ComboBox cbogender;
        private System.Windows.Forms.ComboBox cbocivilstatus;
        private System.Windows.Forms.Label lbldisplayfullname;
        private System.Windows.Forms.Button btndisplay;
        private System.Windows.Forms.Button btnclose;
        private System.Windows.Forms.Button btnincreasewidth;
        private System.Windows.Forms.Button btndecreasewidth;
        private System.Windows.Forms.Button btncenterform;
    }
}

