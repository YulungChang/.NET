namespace 選餐機器
{
    partial class Form4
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cake_checkBox = new System.Windows.Forms.CheckBox();
            this.smoothie_checkBox = new System.Windows.Forms.CheckBox();
            this.juice_checkBox = new System.Windows.Forms.CheckBox();
            this.tea_checkBox = new System.Windows.Forms.CheckBox();
            this.milk_checkBox = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cake_checkBox);
            this.groupBox1.Controls.Add(this.smoothie_checkBox);
            this.groupBox1.Controls.Add(this.juice_checkBox);
            this.groupBox1.Controls.Add(this.tea_checkBox);
            this.groupBox1.Controls.Add(this.milk_checkBox);
            this.groupBox1.Font = new System.Drawing.Font("新細明體", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.groupBox1.Location = new System.Drawing.Point(81, 36);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(638, 290);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "飲料/點心";
            // 
            // cake_checkBox
            // 
            this.cake_checkBox.AutoSize = true;
            this.cake_checkBox.Font = new System.Drawing.Font("新細明體", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.cake_checkBox.Location = new System.Drawing.Point(337, 150);
            this.cake_checkBox.Name = "cake_checkBox";
            this.cake_checkBox.Size = new System.Drawing.Size(90, 32);
            this.cake_checkBox.TabIndex = 4;
            this.cake_checkBox.Text = "蛋糕";
            this.cake_checkBox.UseVisualStyleBackColor = true;
            // 
            // smoothie_checkBox
            // 
            this.smoothie_checkBox.AutoSize = true;
            this.smoothie_checkBox.Font = new System.Drawing.Font("新細明體", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.smoothie_checkBox.Location = new System.Drawing.Point(337, 72);
            this.smoothie_checkBox.Name = "smoothie_checkBox";
            this.smoothie_checkBox.Size = new System.Drawing.Size(90, 32);
            this.smoothie_checkBox.TabIndex = 3;
            this.smoothie_checkBox.Text = "冰沙";
            this.smoothie_checkBox.UseVisualStyleBackColor = true;
            // 
            // juice_checkBox
            // 
            this.juice_checkBox.AutoSize = true;
            this.juice_checkBox.Font = new System.Drawing.Font("新細明體", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.juice_checkBox.Location = new System.Drawing.Point(112, 227);
            this.juice_checkBox.Name = "juice_checkBox";
            this.juice_checkBox.Size = new System.Drawing.Size(90, 32);
            this.juice_checkBox.TabIndex = 2;
            this.juice_checkBox.Text = "果汁";
            this.juice_checkBox.UseVisualStyleBackColor = true;
            // 
            // tea_checkBox
            // 
            this.tea_checkBox.AutoSize = true;
            this.tea_checkBox.Font = new System.Drawing.Font("新細明體", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tea_checkBox.Location = new System.Drawing.Point(112, 150);
            this.tea_checkBox.Name = "tea_checkBox";
            this.tea_checkBox.Size = new System.Drawing.Size(118, 32);
            this.tea_checkBox.TabIndex = 1;
            this.tea_checkBox.Text = "純茶類";
            this.tea_checkBox.UseVisualStyleBackColor = true;
            // 
            // milk_checkBox
            // 
            this.milk_checkBox.AutoSize = true;
            this.milk_checkBox.Font = new System.Drawing.Font("新細明體", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.milk_checkBox.Location = new System.Drawing.Point(112, 72);
            this.milk_checkBox.Name = "milk_checkBox";
            this.milk_checkBox.Size = new System.Drawing.Size(118, 32);
            this.milk_checkBox.TabIndex = 0;
            this.milk_checkBox.Text = "鮮奶類";
            this.milk_checkBox.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("新細明體", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button1.Location = new System.Drawing.Point(483, 349);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(236, 73);
            this.button1.TabIndex = 5;
            this.button1.Text = "確認";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.button1);
            this.Name = "Form4";
            this.Text = "選擇點心/飲料種類";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox cake_checkBox;
        private System.Windows.Forms.CheckBox smoothie_checkBox;
        private System.Windows.Forms.CheckBox juice_checkBox;
        private System.Windows.Forms.CheckBox tea_checkBox;
        private System.Windows.Forms.CheckBox milk_checkBox;
        private System.Windows.Forms.Button button1;
    }
}