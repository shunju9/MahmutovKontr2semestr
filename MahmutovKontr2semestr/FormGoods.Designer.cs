namespace MahmutovKontr2semestr
{
    partial class FormGoods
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGoods));
            this.label1 = new System.Windows.Forms.Label();
            this.labelRole = new System.Windows.Forms.Label();
            this.buttonLeft = new System.Windows.Forms.Button();
            this.buttonRight = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.goodUserControl1 = new MahmutovKontr2semestr.GoodUserControl();
            this.goodUserControl2 = new MahmutovKontr2semestr.GoodUserControl();
            this.goodUserControl3 = new MahmutovKontr2semestr.GoodUserControl();
            this.goodUserControl4 = new MahmutovKontr2semestr.GoodUserControl();
            this.goodUserControl5 = new MahmutovKontr2semestr.GoodUserControl();
            this.goodUserControl6 = new MahmutovKontr2semestr.GoodUserControl();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.Location = new System.Drawing.Point(72, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "label";
            // 
            // labelRole
            // 
            this.labelRole.AutoSize = true;
            this.labelRole.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.labelRole.Location = new System.Drawing.Point(606, 58);
            this.labelRole.Name = "labelRole";
            this.labelRole.Size = new System.Drawing.Size(138, 21);
            this.labelRole.TabIndex = 1;
            this.labelRole.Text = "Администратор";
            // 
            // buttonLeft
            // 
            this.buttonLeft.Location = new System.Drawing.Point(31, 275);
            this.buttonLeft.Name = "buttonLeft";
            this.buttonLeft.Size = new System.Drawing.Size(33, 98);
            this.buttonLeft.TabIndex = 2;
            this.buttonLeft.Text = "<";
            this.buttonLeft.UseVisualStyleBackColor = true;
            this.buttonLeft.Click += new System.EventHandler(this.buttonLeft_Click);
            // 
            // buttonRight
            // 
            this.buttonRight.Location = new System.Drawing.Point(741, 275);
            this.buttonRight.Name = "buttonRight";
            this.buttonRight.Size = new System.Drawing.Size(28, 98);
            this.buttonRight.TabIndex = 3;
            this.buttonRight.Text = ">";
            this.buttonRight.UseVisualStyleBackColor = true;
            this.buttonRight.Click += new System.EventHandler(this.buttonRight_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.goodUserControl6);
            this.groupBox1.Controls.Add(this.goodUserControl5);
            this.groupBox1.Controls.Add(this.goodUserControl4);
            this.groupBox1.Controls.Add(this.goodUserControl3);
            this.groupBox1.Controls.Add(this.goodUserControl2);
            this.groupBox1.Controls.Add(this.goodUserControl1);
            this.groupBox1.Location = new System.Drawing.Point(119, 101);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(587, 492);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            // 
            // goodUserControl1
            // 
            this.goodUserControl1.Location = new System.Drawing.Point(21, 12);
            this.goodUserControl1.Name = "goodUserControl1";
            this.goodUserControl1.Size = new System.Drawing.Size(157, 231);
            this.goodUserControl1.TabIndex = 0;
            // 
            // goodUserControl2
            // 
            this.goodUserControl2.Location = new System.Drawing.Point(217, 12);
            this.goodUserControl2.Name = "goodUserControl2";
            this.goodUserControl2.Size = new System.Drawing.Size(157, 231);
            this.goodUserControl2.TabIndex = 1;
            // 
            // goodUserControl3
            // 
            this.goodUserControl3.Location = new System.Drawing.Point(414, 12);
            this.goodUserControl3.Name = "goodUserControl3";
            this.goodUserControl3.Size = new System.Drawing.Size(157, 231);
            this.goodUserControl3.TabIndex = 2;
            // 
            // goodUserControl4
            // 
            this.goodUserControl4.Location = new System.Drawing.Point(21, 232);
            this.goodUserControl4.Name = "goodUserControl4";
            this.goodUserControl4.Size = new System.Drawing.Size(157, 231);
            this.goodUserControl4.TabIndex = 3;
            // 
            // goodUserControl5
            // 
            this.goodUserControl5.Location = new System.Drawing.Point(217, 232);
            this.goodUserControl5.Name = "goodUserControl5";
            this.goodUserControl5.Size = new System.Drawing.Size(157, 231);
            this.goodUserControl5.TabIndex = 4;
            // 
            // goodUserControl6
            // 
            this.goodUserControl6.Location = new System.Drawing.Point(414, 232);
            this.goodUserControl6.Name = "goodUserControl6";
            this.goodUserControl6.Size = new System.Drawing.Size(157, 231);
            this.goodUserControl6.TabIndex = 5;
            // 
            // FormGoods
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 641);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.buttonRight);
            this.Controls.Add(this.buttonLeft);
            this.Controls.Add(this.labelRole);
            this.Controls.Add(this.label1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormGoods";
            this.Text = "FormGoods";
            this.Load += new System.EventHandler(this.FormGoods_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label labelRole;
        private System.Windows.Forms.Button buttonLeft;
        private System.Windows.Forms.Button buttonRight;
        private System.Windows.Forms.GroupBox groupBox1;
        private GoodUserControl goodUserControl6;
        private GoodUserControl goodUserControl5;
        private GoodUserControl goodUserControl4;
        private GoodUserControl goodUserControl3;
        private GoodUserControl goodUserControl2;
        private GoodUserControl goodUserControl1;
    }
}