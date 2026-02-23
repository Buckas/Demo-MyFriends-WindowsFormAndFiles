namespace Demo_MyFriends_WindowsFormAndFiles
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
            this.btnLoadDataFromFile = new System.Windows.Forms.Button();
            this.btnSaveDataToFile = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtInputFamilyName = new System.Windows.Forms.TextBox();
            this.txtInputGivenName = new System.Windows.Forms.TextBox();
            this.btnAddFriend = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMyFriends = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // btnLoadDataFromFile
            // 
            this.btnLoadDataFromFile.Location = new System.Drawing.Point(12, 12);
            this.btnLoadDataFromFile.Name = "btnLoadDataFromFile";
            this.btnLoadDataFromFile.Size = new System.Drawing.Size(347, 77);
            this.btnLoadDataFromFile.TabIndex = 0;
            this.btnLoadDataFromFile.Text = "Load Friends";
            this.btnLoadDataFromFile.UseVisualStyleBackColor = true;
            this.btnLoadDataFromFile.Click += new System.EventHandler(this.btnLoadDataFromFile_Click);
            // 
            // btnSaveDataToFile
            // 
            this.btnSaveDataToFile.Location = new System.Drawing.Point(491, 12);
            this.btnSaveDataToFile.Name = "btnSaveDataToFile";
            this.btnSaveDataToFile.Size = new System.Drawing.Size(297, 77);
            this.btnSaveDataToFile.TabIndex = 1;
            this.btnSaveDataToFile.Text = "Save Friends";
            this.btnSaveDataToFile.UseVisualStyleBackColor = true;
            this.btnSaveDataToFile.Click += new System.EventHandler(this.btnSaveDataToFile_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Fuchsia;
            this.label1.Location = new System.Drawing.Point(13, 120);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(189, 36);
            this.label1.TabIndex = 2;
            this.label1.Text = "Add Friends";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Fuchsia;
            this.label2.Location = new System.Drawing.Point(13, 182);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 20);
            this.label2.TabIndex = 3;
            this.label2.Text = "Family name:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Fuchsia;
            this.label3.Location = new System.Drawing.Point(20, 221);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 20);
            this.label3.TabIndex = 4;
            this.label3.Text = "GIven name:";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtInputFamilyName
            // 
            this.txtInputFamilyName.Location = new System.Drawing.Point(141, 179);
            this.txtInputFamilyName.Name = "txtInputFamilyName";
            this.txtInputFamilyName.Size = new System.Drawing.Size(218, 22);
            this.txtInputFamilyName.TabIndex = 5;
            // 
            // txtInputGivenName
            // 
            this.txtInputGivenName.Location = new System.Drawing.Point(140, 219);
            this.txtInputGivenName.Name = "txtInputGivenName";
            this.txtInputGivenName.Size = new System.Drawing.Size(219, 22);
            this.txtInputGivenName.TabIndex = 6;
            // 
            // btnAddFriend
            // 
            this.btnAddFriend.Location = new System.Drawing.Point(140, 258);
            this.btnAddFriend.Name = "btnAddFriend";
            this.btnAddFriend.Size = new System.Drawing.Size(219, 35);
            this.btnAddFriend.TabIndex = 7;
            this.btnAddFriend.Text = "Add Friend";
            this.btnAddFriend.UseVisualStyleBackColor = true;
            this.btnAddFriend.Click += new System.EventHandler(this.btnAddFriend_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label4.Location = new System.Drawing.Point(485, 120);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(189, 36);
            this.label4.TabIndex = 8;
            this.label4.Text = "Add Friends";
            // 
            // txtMyFriends
            // 
            this.txtMyFriends.Location = new System.Drawing.Point(491, 182);
            this.txtMyFriends.Multiline = true;
            this.txtMyFriends.Name = "txtMyFriends";
            this.txtMyFriends.Size = new System.Drawing.Size(297, 256);
            this.txtMyFriends.TabIndex = 9;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.txtMyFriends);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnAddFriend);
            this.Controls.Add(this.txtInputGivenName);
            this.Controls.Add(this.txtInputFamilyName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSaveDataToFile);
            this.Controls.Add(this.btnLoadDataFromFile);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnLoadDataFromFile;
        private System.Windows.Forms.Button btnSaveDataToFile;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtInputFamilyName;
        private System.Windows.Forms.TextBox txtInputGivenName;
        private System.Windows.Forms.Button btnAddFriend;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMyFriends;
    }
}

