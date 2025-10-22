namespace HotelTransylvania
{
    partial class SignUpPage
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
            lblUsername = new Label();
            lblPass = new Label();
            txtFullName = new TextBox();
            txtPassword = new TextBox();
            btnReg = new Button();
            label1 = new Label();
            lblFirstname = new Label();
            txtUsername = new TextBox();
            label2 = new Label();
            linkLogin = new LinkLabel();
            lblLastname = new Label();
            txtEmail = new TextBox();
            panel1 = new Panel();
            btn_Cancel = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Font = new Font("Segoe UI Historic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUsername.ForeColor = SystemColors.ActiveCaptionText;
            lblUsername.Location = new Point(62, 147);
            lblUsername.Margin = new Padding(4, 0, 4, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(61, 13);
            lblUsername.TabIndex = 0;
            lblUsername.Text = "Username:";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.BackColor = Color.Transparent;
            lblPass.Font = new Font("Segoe UI Historic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblPass.ForeColor = SystemColors.ActiveCaptionText;
            lblPass.Location = new Point(64, 194);
            lblPass.Margin = new Padding(4, 0, 4, 0);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(59, 13);
            lblPass.TabIndex = 1;
            lblPass.Text = "Password:";
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(148, 61);
            txtFullName.Margin = new Padding(4, 3, 4, 3);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(171, 23);
            txtFullName.TabIndex = 2;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(148, 190);
            txtPassword.Margin = new Padding(4, 3, 4, 3);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(171, 23);
            txtPassword.TabIndex = 3;
            txtPassword.TextChanged += txtPassword_TextChanged;
            // 
            // btnReg
            // 
            btnReg.BackColor = Color.DeepSkyBlue;
            btnReg.BackgroundImageLayout = ImageLayout.Stretch;
            btnReg.FlatStyle = FlatStyle.Popup;
            btnReg.Font = new Font("Segoe UI Historic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnReg.ForeColor = SystemColors.ActiveCaptionText;
            btnReg.Location = new Point(100, 248);
            btnReg.Margin = new Padding(4, 3, 4, 3);
            btnReg.Name = "btnReg";
            btnReg.Size = new Size(91, 31);
            btnReg.TabIndex = 4;
            btnReg.Text = "Register";
            btnReg.UseVisualStyleBackColor = false;
            btnReg.Click += btnReg_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Historic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(100, 12);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(189, 32);
            label1.TabIndex = 5;
            label1.Text = "REGISTER HERE";
            label1.Click += label1_Click;
            // 
            // lblFirstname
            // 
            lblFirstname.AutoSize = true;
            lblFirstname.BackColor = Color.Transparent;
            lblFirstname.Font = new Font("Segoe UI Historic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFirstname.ForeColor = SystemColors.ActiveCaptionText;
            lblFirstname.Location = new Point(54, 69);
            lblFirstname.Margin = new Padding(4, 0, 4, 0);
            lblFirstname.Name = "lblFirstname";
            lblFirstname.Size = new Size(58, 13);
            lblFirstname.TabIndex = 6;
            lblFirstname.Text = "FullName:";
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(148, 143);
            txtUsername.Margin = new Padding(4, 3, 4, 3);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(171, 23);
            txtUsername.TabIndex = 7;
            txtUsername.TextChanged += txtUsername_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Historic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(118, 337);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(137, 13);
            label2.TabIndex = 8;
            label2.Text = "Already have an account?";
            // 
            // linkLogin
            // 
            linkLogin.AutoSize = true;
            linkLogin.BackColor = Color.Transparent;
            linkLogin.Font = new Font("Segoe UI Historic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            linkLogin.ForeColor = SystemColors.ActiveCaptionText;
            linkLogin.LinkColor = Color.Cyan;
            linkLogin.Location = new Point(176, 359);
            linkLogin.Margin = new Padding(4, 0, 4, 0);
            linkLogin.Name = "linkLogin";
            linkLogin.Size = new Size(36, 13);
            linkLogin.TabIndex = 9;
            linkLogin.TabStop = true;
            linkLogin.Text = "Login";
            linkLogin.LinkClicked += linkLogin_LinkClicked;
            // 
            // lblLastname
            // 
            lblLastname.AutoSize = true;
            lblLastname.BackColor = Color.Transparent;
            lblLastname.Font = new Font("Segoe UI Historic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLastname.ForeColor = SystemColors.ActiveCaptionText;
            lblLastname.Location = new Point(82, 99);
            lblLastname.Margin = new Padding(4, 0, 4, 0);
            lblLastname.Name = "lblLastname";
            lblLastname.Size = new Size(37, 13);
            lblLastname.TabIndex = 10;
            lblLastname.Text = "Email:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(148, 96);
            txtEmail.Margin = new Padding(4, 3, 4, 3);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(171, 23);
            txtEmail.TabIndex = 11;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btn_Cancel);
            panel1.Controls.Add(txtEmail);
            panel1.Controls.Add(lblLastname);
            panel1.Controls.Add(linkLogin);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(txtUsername);
            panel1.Controls.Add(lblFirstname);
            panel1.Controls.Add(btnReg);
            panel1.Controls.Add(txtPassword);
            panel1.Controls.Add(txtFullName);
            panel1.Controls.Add(lblPass);
            panel1.Controls.Add(lblUsername);
            panel1.Location = new Point(561, 211);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(368, 407);
            panel1.TabIndex = 12;
            // 
            // btn_Cancel
            // 
            btn_Cancel.BackColor = Color.Silver;
            btn_Cancel.BackgroundImageLayout = ImageLayout.Stretch;
            btn_Cancel.FlatStyle = FlatStyle.Popup;
            btn_Cancel.Font = new Font("Segoe UI Historic", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btn_Cancel.ForeColor = SystemColors.ActiveCaptionText;
            btn_Cancel.Location = new Point(229, 250);
            btn_Cancel.Margin = new Padding(4, 3, 4, 3);
            btn_Cancel.Name = "btn_Cancel";
            btn_Cancel.Size = new Size(91, 27);
            btn_Cancel.TabIndex = 12;
            btn_Cancel.Text = "Cancel";
            btn_Cancel.UseVisualStyleBackColor = false;
            // 
            // SignUpPage
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bytelodge__1_;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1148, 749);
            Controls.Add(panel1);
            DoubleBuffered = true;
            Margin = new Padding(4, 3, 4, 3);
            Name = "SignUpPage";
            Text = "SignupForm";
            Load += SignUpPage_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPass;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnReg;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblFirstname;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.LinkLabel linkLogin;
        private System.Windows.Forms.Label lblLastname;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Cancel;
    }
}

