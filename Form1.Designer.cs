namespace cloudFinal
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.textBox_envType = new System.Windows.Forms.TextBox();
            this.textBox_Uri = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_primaryKey = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBoxId = new System.Windows.Forms.TextBox();
            this.textBoxName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_mail = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.groupBox30 = new System.Windows.Forms.GroupBox();
            this.richTextBox_logData = new System.Windows.Forms.RichTextBox();
            this.btn_refreshData = new System.Windows.Forms.Button();
            this.btn_resetData = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.dataGridView_Ex38 = new System.Windows.Forms.DataGridView();
            this.comboBox_Ex38 = new System.Windows.Forms.ComboBox();
            this.btn_Ex38 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button_CrateDataInCloud = new System.Windows.Forms.Button();
            this.textBox_DatabaseNameToCreate = new System.Windows.Forms.TextBox();
            this.textBox_containerNameToCreate = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.groupBox30.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Ex38)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Location = new System.Drawing.Point(4, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1131, 719);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.LightCyan;
            this.tabPage1.Controls.Add(this.groupBox3);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1123, 690);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Cloud Account information";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.textBox_envType);
            this.groupBox3.Controls.Add(this.textBox_Uri);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.textBox_primaryKey);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox3.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox3.Location = new System.Drawing.Point(18, 328);
            this.groupBox3.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox3.Size = new System.Drawing.Size(1075, 302);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "env Data";
            // 
            // textBox_envType
            // 
            this.textBox_envType.Location = new System.Drawing.Point(264, 42);
            this.textBox_envType.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_envType.Name = "textBox_envType";
            this.textBox_envType.ReadOnly = true;
            this.textBox_envType.Size = new System.Drawing.Size(526, 34);
            this.textBox_envType.TabIndex = 1;
            // 
            // textBox_Uri
            // 
            this.textBox_Uri.Location = new System.Drawing.Point(264, 98);
            this.textBox_Uri.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_Uri.Name = "textBox_Uri";
            this.textBox_Uri.ReadOnly = true;
            this.textBox_Uri.Size = new System.Drawing.Size(526, 34);
            this.textBox_Uri.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label4.Location = new System.Drawing.Point(135, 46);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(114, 29);
            this.label4.TabIndex = 0;
            this.label4.Text = "Env Type";
            // 
            // textBox_primaryKey
            // 
            this.textBox_primaryKey.Location = new System.Drawing.Point(264, 143);
            this.textBox_primaryKey.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_primaryKey.Name = "textBox_primaryKey";
            this.textBox_primaryKey.ReadOnly = true;
            this.textBox_primaryKey.Size = new System.Drawing.Size(526, 34);
            this.textBox_primaryKey.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label5.Location = new System.Drawing.Point(196, 98);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(40, 29);
            this.label5.TabIndex = 0;
            this.label5.Text = "uri";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label6.Location = new System.Drawing.Point(113, 146);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(138, 29);
            this.label6.TabIndex = 0;
            this.label6.Text = "Primary key";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBoxId);
            this.groupBox1.Controls.Add(this.textBoxName);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.textBox_mail);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox1.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox1.Location = new System.Drawing.Point(7, 38);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(1086, 259);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Developer Details";
            // 
            // textBoxId
            // 
            this.textBoxId.Location = new System.Drawing.Point(264, 41);
            this.textBoxId.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxId.Name = "textBoxId";
            this.textBoxId.ReadOnly = true;
            this.textBoxId.Size = new System.Drawing.Size(537, 34);
            this.textBoxId.TabIndex = 1;
            // 
            // textBoxName
            // 
            this.textBoxName.Location = new System.Drawing.Point(264, 131);
            this.textBoxName.Margin = new System.Windows.Forms.Padding(4);
            this.textBoxName.Name = "textBoxName";
            this.textBoxName.ReadOnly = true;
            this.textBoxName.Size = new System.Drawing.Size(537, 34);
            this.textBoxName.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label1.Location = new System.Drawing.Point(179, 46);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(36, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "ID";
            // 
            // textBox_mail
            // 
            this.textBox_mail.Location = new System.Drawing.Point(264, 192);
            this.textBox_mail.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_mail.Name = "textBox_mail";
            this.textBox_mail.ReadOnly = true;
            this.textBox_mail.Size = new System.Drawing.Size(537, 34);
            this.textBox_mail.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label2.Location = new System.Drawing.Point(19, 134);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(196, 29);
            this.label2.TabIndex = 0;
            this.label2.Text = "Developer Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label3.Location = new System.Drawing.Point(141, 192);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 29);
            this.label3.TabIndex = 0;
            this.label3.Text = "Email";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.LightCyan;
            this.tabPage2.Controls.Add(this.groupBox30);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1123, 690);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Log";
            this.tabPage2.Enter += new System.EventHandler(this.tabPage2_Enter);
            // 
            // groupBox30
            // 
            this.groupBox30.Controls.Add(this.richTextBox_logData);
            this.groupBox30.Controls.Add(this.btn_refreshData);
            this.groupBox30.Controls.Add(this.btn_resetData);
            this.groupBox30.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox30.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox30.Location = new System.Drawing.Point(53, 26);
            this.groupBox30.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox30.Name = "groupBox30";
            this.groupBox30.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox30.Size = new System.Drawing.Size(1016, 657);
            this.groupBox30.TabIndex = 14;
            this.groupBox30.TabStop = false;
            this.groupBox30.Text = "Log data";
            // 
            // richTextBox_logData
            // 
            this.richTextBox_logData.Location = new System.Drawing.Point(25, 34);
            this.richTextBox_logData.Margin = new System.Windows.Forms.Padding(4);
            this.richTextBox_logData.Name = "richTextBox_logData";
            this.richTextBox_logData.Size = new System.Drawing.Size(982, 498);
            this.richTextBox_logData.TabIndex = 11;
            this.richTextBox_logData.Text = "";
            // 
            // btn_refreshData
            // 
            this.btn_refreshData.Location = new System.Drawing.Point(52, 568);
            this.btn_refreshData.Margin = new System.Windows.Forms.Padding(4);
            this.btn_refreshData.Name = "btn_refreshData";
            this.btn_refreshData.Size = new System.Drawing.Size(308, 42);
            this.btn_refreshData.TabIndex = 10;
            this.btn_refreshData.Text = "refresh data";
            this.btn_refreshData.UseVisualStyleBackColor = true;
            this.btn_refreshData.Click += new System.EventHandler(this.btn_refreshData_Click);
            // 
            // btn_resetData
            // 
            this.btn_resetData.Location = new System.Drawing.Point(435, 568);
            this.btn_resetData.Margin = new System.Windows.Forms.Padding(4);
            this.btn_resetData.Name = "btn_resetData";
            this.btn_resetData.Size = new System.Drawing.Size(308, 42);
            this.btn_resetData.TabIndex = 2;
            this.btn_resetData.Text = "reset data";
            this.btn_resetData.UseVisualStyleBackColor = true;
            this.btn_resetData.Click += new System.EventHandler(this.btn_resetData_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.LightCyan;
            this.tabPage3.Controls.Add(this.groupBox4);
            this.tabPage3.Controls.Add(this.groupBox2);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1123, 690);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "DBs And Containers";
            this.tabPage3.Enter += new System.EventHandler(this.tabPage3_Enter);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.dataGridView_Ex38);
            this.groupBox4.Controls.Add(this.comboBox_Ex38);
            this.groupBox4.Controls.Add(this.btn_Ex38);
            this.groupBox4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox4.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox4.Location = new System.Drawing.Point(28, 218);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox4.Size = new System.Drawing.Size(1016, 452);
            this.groupBox4.TabIndex = 13;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Tables With All Objects";
            // 
            // dataGridView_Ex38
            // 
            this.dataGridView_Ex38.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_Ex38.Location = new System.Drawing.Point(35, 198);
            this.dataGridView_Ex38.Name = "dataGridView_Ex38";
            this.dataGridView_Ex38.ReadOnly = true;
            this.dataGridView_Ex38.RowHeadersWidth = 51;
            this.dataGridView_Ex38.RowTemplate.Height = 24;
            this.dataGridView_Ex38.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView_Ex38.Size = new System.Drawing.Size(895, 192);
            this.dataGridView_Ex38.TabIndex = 7;
            this.dataGridView_Ex38.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView_Ex38_CellClick_1);
            // 
            // comboBox_Ex38
            // 
            this.comboBox_Ex38.FormattingEnabled = true;
            this.comboBox_Ex38.Location = new System.Drawing.Point(0, 140);
            this.comboBox_Ex38.Margin = new System.Windows.Forms.Padding(4);
            this.comboBox_Ex38.Name = "comboBox_Ex38";
            this.comboBox_Ex38.Size = new System.Drawing.Size(950, 37);
            this.comboBox_Ex38.TabIndex = 6;
            // 
            // btn_Ex38
            // 
            this.btn_Ex38.Location = new System.Drawing.Point(0, 51);
            this.btn_Ex38.Margin = new System.Windows.Forms.Padding(4);
            this.btn_Ex38.Name = "btn_Ex38";
            this.btn_Ex38.Size = new System.Drawing.Size(966, 42);
            this.btn_Ex38.TabIndex = 2;
            this.btn_Ex38.Text = "show all objects from Tables in cloud";
            this.btn_Ex38.UseVisualStyleBackColor = true;
            this.btn_Ex38.Click += new System.EventHandler(this.btn_Ex38_Click_1);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button_CrateDataInCloud);
            this.groupBox2.Controls.Add(this.textBox_DatabaseNameToCreate);
            this.groupBox2.Controls.Add(this.textBox_containerNameToCreate);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.groupBox2.ForeColor = System.Drawing.Color.Maroon;
            this.groupBox2.Location = new System.Drawing.Point(28, 7);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(1016, 185);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Create DBs And Containers";
            // 
            // button_CrateDataInCloud
            // 
            this.button_CrateDataInCloud.Location = new System.Drawing.Point(323, 112);
            this.button_CrateDataInCloud.Margin = new System.Windows.Forms.Padding(4);
            this.button_CrateDataInCloud.Name = "button_CrateDataInCloud";
            this.button_CrateDataInCloud.Size = new System.Drawing.Size(303, 52);
            this.button_CrateDataInCloud.TabIndex = 2;
            this.button_CrateDataInCloud.Text = "create data in cloud";
            this.button_CrateDataInCloud.UseVisualStyleBackColor = true;
            this.button_CrateDataInCloud.Click += new System.EventHandler(this.button_CrateDataInCloud_Click);
            // 
            // textBox_DatabaseNameToCreate
            // 
            this.textBox_DatabaseNameToCreate.Location = new System.Drawing.Point(155, 42);
            this.textBox_DatabaseNameToCreate.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_DatabaseNameToCreate.Name = "textBox_DatabaseNameToCreate";
            this.textBox_DatabaseNameToCreate.Size = new System.Drawing.Size(215, 34);
            this.textBox_DatabaseNameToCreate.TabIndex = 1;
            // 
            // textBox_containerNameToCreate
            // 
            this.textBox_containerNameToCreate.Location = new System.Drawing.Point(676, 42);
            this.textBox_containerNameToCreate.Margin = new System.Windows.Forms.Padding(4);
            this.textBox_containerNameToCreate.Name = "textBox_containerNameToCreate";
            this.textBox_containerNameToCreate.Size = new System.Drawing.Size(215, 34);
            this.textBox_containerNameToCreate.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label7.Location = new System.Drawing.Point(28, 46);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(117, 29);
            this.label7.TabIndex = 0;
            this.label7.Text = "DataBase";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(177)));
            this.label8.Location = new System.Drawing.Point(532, 48);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(117, 29);
            this.label8.TabIndex = 0;
            this.label8.Text = "Container";
            // 
            // tabPage4
            // 
            this.tabPage4.BackColor = System.Drawing.Color.LightCyan;
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1123, 690);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "tabPage4";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1135, 733);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.groupBox30.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_Ex38)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox textBox_envType;
        private System.Windows.Forms.TextBox textBox_Uri;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_primaryKey;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox textBoxId;
        private System.Windows.Forms.TextBox textBoxName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_mail;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox30;
        private System.Windows.Forms.RichTextBox richTextBox_logData;
        private System.Windows.Forms.Button btn_refreshData;
        private System.Windows.Forms.Button btn_resetData;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button_CrateDataInCloud;
        private System.Windows.Forms.TextBox textBox_DatabaseNameToCreate;
        private System.Windows.Forms.TextBox textBox_containerNameToCreate;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.DataGridView dataGridView_Ex38;
        private System.Windows.Forms.ComboBox comboBox_Ex38;
        private System.Windows.Forms.Button btn_Ex38;
    }
}

