namespace Bai1_ss2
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnEnter = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDisplaySum = new System.Windows.Forms.TextBox();
            this.btnDeleteChose = new System.Windows.Forms.Button();
            this.btnDeleteAll = new System.Windows.Forms.Button();
            this.btnDeleteFirst = new System.Windows.Forms.Button();
            this.btnDeleteEnd = new System.Windows.Forms.Button();
            this.lvDisplay = new System.Windows.Forms.ListView();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.label1.Font = new System.Drawing.Font("Times New Roman", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(-2, -3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(801, 90);
            this.label1.TabIndex = 0;
            this.label1.Text = "KHAI BÁO Y TẾ ĐIỆN TỬ";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label2.Location = new System.Drawing.Point(-6, 87);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(338, 364);
            this.label2.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label3.Location = new System.Drawing.Point(12, 128);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(105, 28);
            this.label3.TabIndex = 3;
            this.label3.Text = "Họ tên:";
            // 
            // txtName
            // 
            this.txtName.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtName.Location = new System.Drawing.Point(96, 126);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(203, 30);
            this.txtName.TabIndex = 4;
            // 
            // btnEnter
            // 
            this.btnEnter.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnEnter.Location = new System.Drawing.Point(85, 184);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(138, 31);
            this.btnEnter.TabIndex = 0;
            this.btnEnter.Text = "Nhập thông tin";
            this.btnEnter.UseVisualStyleBackColor = true;
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.label4.Location = new System.Drawing.Point(338, 298);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(279, 28);
            this.label4.TabIndex = 6;
            this.label4.Text = "Tổng số người đã khai báo:";
            // 
            // txtDisplaySum
            // 
            this.txtDisplaySum.Location = new System.Drawing.Point(610, 298);
            this.txtDisplaySum.Name = "txtDisplaySum";
            this.txtDisplaySum.Size = new System.Drawing.Size(178, 22);
            this.txtDisplaySum.TabIndex = 7;
            // 
            // btnDeleteChose
            // 
            this.btnDeleteChose.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDeleteChose.Location = new System.Drawing.Point(357, 341);
            this.btnDeleteChose.Name = "btnDeleteChose";
            this.btnDeleteChose.Size = new System.Drawing.Size(184, 33);
            this.btnDeleteChose.TabIndex = 1;
            this.btnDeleteChose.Text = "Xoá thông tin đang chọn";
            this.btnDeleteChose.UseVisualStyleBackColor = true;
            this.btnDeleteChose.Click += new System.EventHandler(this.btnDeleteChose_Click);
            // 
            // btnDeleteAll
            // 
            this.btnDeleteAll.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDeleteAll.Location = new System.Drawing.Point(357, 396);
            this.btnDeleteAll.Name = "btnDeleteAll";
            this.btnDeleteAll.Size = new System.Drawing.Size(184, 33);
            this.btnDeleteAll.TabIndex = 3;
            this.btnDeleteAll.Text = "Xoá tất cả thông tin";
            this.btnDeleteAll.UseVisualStyleBackColor = true;
            this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
            // 
            // btnDeleteFirst
            // 
            this.btnDeleteFirst.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDeleteFirst.Location = new System.Drawing.Point(573, 341);
            this.btnDeleteFirst.Name = "btnDeleteFirst";
            this.btnDeleteFirst.Size = new System.Drawing.Size(203, 33);
            this.btnDeleteFirst.TabIndex = 2;
            this.btnDeleteFirst.Text = "Xoá thông tin đầu";
            this.btnDeleteFirst.UseVisualStyleBackColor = true;
            this.btnDeleteFirst.Click += new System.EventHandler(this.btnDeleteFirst_Click);
            // 
            // btnDeleteEnd
            // 
            this.btnDeleteEnd.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDeleteEnd.Location = new System.Drawing.Point(573, 396);
            this.btnDeleteEnd.Name = "btnDeleteEnd";
            this.btnDeleteEnd.Size = new System.Drawing.Size(203, 33);
            this.btnDeleteEnd.TabIndex = 4;
            this.btnDeleteEnd.Text = "Xoá thông tin cuối";
            this.btnDeleteEnd.UseVisualStyleBackColor = true;
            this.btnDeleteEnd.Click += new System.EventHandler(this.btnDeleteEnd_Click);
            // 
            // lvDisplay
            // 
            this.lvDisplay.HideSelection = false;
            this.lvDisplay.Location = new System.Drawing.Point(343, 91);
            this.lvDisplay.Name = "lvDisplay";
            this.lvDisplay.Size = new System.Drawing.Size(445, 191);
            this.lvDisplay.TabIndex = 12;
            this.lvDisplay.UseCompatibleStateImageBehavior = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lvDisplay);
            this.Controls.Add(this.btnDeleteEnd);
            this.Controls.Add(this.btnDeleteFirst);
            this.Controls.Add(this.btnDeleteAll);
            this.Controls.Add(this.btnDeleteChose);
            this.Controls.Add(this.txtDisplaySum);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnEnter);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khai Báo Y Tế Điện Tử";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDisplaySum;
        private System.Windows.Forms.Button btnDeleteChose;
        private System.Windows.Forms.Button btnDeleteAll;
        private System.Windows.Forms.Button btnDeleteFirst;
        private System.Windows.Forms.Button btnDeleteEnd;
        private System.Windows.Forms.ListView lvDisplay;
    }
}

