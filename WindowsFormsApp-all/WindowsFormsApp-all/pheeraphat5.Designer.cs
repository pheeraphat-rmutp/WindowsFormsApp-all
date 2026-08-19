namespace WindowsFormsApp_all
{
    partial class pheeraphat5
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
            this.X = new System.Windows.Forms.TextBox();
            this.Y = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.GY = new System.Windows.Forms.TextBox();
            this.GX = new System.Windows.Forms.TextBox();
            this.OPA = new System.Windows.Forms.TextBox();
            this.OPB = new System.Windows.Forms.TextBox();
            this.OPC = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.FX = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // X
            // 
            this.X.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.X.Location = new System.Drawing.Point(203, 128);
            this.X.Name = "X";
            this.X.Size = new System.Drawing.Size(191, 31);
            this.X.TabIndex = 0;
            this.X.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // Y
            // 
            this.Y.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.Y.Location = new System.Drawing.Point(203, 182);
            this.Y.Name = "Y";
            this.Y.Size = new System.Drawing.Size(191, 31);
            this.Y.TabIndex = 1;
            this.Y.TextChanged += new System.EventHandler(this.Y_TextChanged);
            this.Y.Enter += new System.EventHandler(this.Y_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(122, 124);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 25);
            this.label1.TabIndex = 2;
            this.label1.Text = "ค่า X";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(122, 178);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "ค่า Y";
            // 
            // GY
            // 
            this.GY.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.GY.Location = new System.Drawing.Point(629, 226);
            this.GY.Name = "GY";
            this.GY.Size = new System.Drawing.Size(191, 31);
            this.GY.TabIndex = 5;
            this.GY.TextChanged += new System.EventHandler(this.GY_TextChanged);
            this.GY.Enter += new System.EventHandler(this.GX_ENTER);
            // 
            // GX
            // 
            this.GX.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.GX.Location = new System.Drawing.Point(629, 172);
            this.GX.Name = "GX";
            this.GX.Size = new System.Drawing.Size(191, 31);
            this.GX.TabIndex = 4;
            this.GX.Enter += new System.EventHandler(this.GY_ENTER);
            // 
            // OPA
            // 
            this.OPA.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.OPA.Location = new System.Drawing.Point(629, 280);
            this.OPA.Name = "OPA";
            this.OPA.Size = new System.Drawing.Size(191, 31);
            this.OPA.TabIndex = 7;
            this.OPA.Enter += new System.EventHandler(this.FXGX_ENTER);
            // 
            // OPB
            // 
            this.OPB.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.OPB.Location = new System.Drawing.Point(629, 335);
            this.OPB.Name = "OPB";
            this.OPB.Size = new System.Drawing.Size(191, 31);
            this.OPB.TabIndex = 6;
            this.OPB.Enter += new System.EventHandler(this.FX_GX_ENTER);
            // 
            // OPC
            // 
            this.OPC.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.OPC.Location = new System.Drawing.Point(629, 389);
            this.OPC.Name = "OPC";
            this.OPC.Size = new System.Drawing.Size(191, 31);
            this.OPC.TabIndex = 8;
            this.OPC.Enter += new System.EventHandler(this.FXxGX_ENTER);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(494, 232);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(76, 25);
            this.label3.TabIndex = 10;
            this.label3.Text = "ค่า g(x)";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(494, 178);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(76, 25);
            this.label4.TabIndex = 9;
            this.label4.Text = "ค่า g(y)";
            this.label4.Click += new System.EventHandler(this.label4_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(495, 340);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(126, 25);
            this.label5.TabIndex = 12;
            this.label5.Text = "ค่า f(x) - g(x)";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(495, 286);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(131, 25);
            this.label6.TabIndex = 11;
            this.label6.Text = "ค่า f(x) + g(x)";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(493, 395);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(127, 25);
            this.label7.TabIndex = 13;
            this.label7.Text = "ค่า f(x) * g(x)";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(494, 122);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(70, 25);
            this.label8.TabIndex = 16;
            this.label8.Text = "ค่า f(x)";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // FX
            // 
            this.FX.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(222)));
            this.FX.Location = new System.Drawing.Point(629, 116);
            this.FX.Name = "FX";
            this.FX.Size = new System.Drawing.Size(191, 31);
            this.FX.TabIndex = 15;
            this.FX.TextChanged += new System.EventHandler(this.textBox1_TextChanged_1);
            this.FX.Enter += new System.EventHandler(this.FX_ENTER);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(629, 474);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(191, 37);
            this.button2.TabIndex = 17;
            this.button2.Text = "ออก";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            this.button2.Enter += new System.EventHandler(this.button2_Enter);
            // 
            // pheeraphat5
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(924, 555);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.FX);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.OPC);
            this.Controls.Add(this.OPA);
            this.Controls.Add(this.OPB);
            this.Controls.Add(this.GY);
            this.Controls.Add(this.GX);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Y);
            this.Controls.Add(this.X);
            this.Name = "pheeraphat5";
            this.Text = "อัลกอริทึม";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox X;
        private System.Windows.Forms.TextBox Y;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox GX;
        private System.Windows.Forms.TextBox GY;
        private System.Windows.Forms.TextBox OPA;
        private System.Windows.Forms.TextBox OPB;
        private System.Windows.Forms.TextBox OPC;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox FX;
        private System.Windows.Forms.Button button2;
    }
}