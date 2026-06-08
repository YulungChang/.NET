namespace 選餐機器
{
    partial class Form2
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form2));
            this.label1 = new System.Windows.Forms.Label();
            this.drink_button = new System.Windows.Forms.Button();
            this.food_button = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("新細明體", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label1.Location = new System.Drawing.Point(60, 73);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(438, 40);
            this.label1.TabIndex = 5;
            this.label1.Text = "請選擇想吃的食物種類:";
            // 
            // drink_button
            // 
            this.drink_button.Font = new System.Drawing.Font("新細明體", 31.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.drink_button.Location = new System.Drawing.Point(431, 182);
            this.drink_button.Name = "drink_button";
            this.drink_button.Size = new System.Drawing.Size(339, 195);
            this.drink_button.TabIndex = 4;
            this.drink_button.Text = "飲料、點心";
            this.drink_button.UseVisualStyleBackColor = true;
            this.drink_button.Click += new System.EventHandler(this.drink_button_Click);
            // 
            // food_button
            // 
            this.food_button.Font = new System.Drawing.Font("新細明體", 31.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.food_button.Location = new System.Drawing.Point(58, 182);
            this.food_button.Name = "food_button";
            this.food_button.Size = new System.Drawing.Size(330, 195);
            this.food_button.TabIndex = 3;
            this.food_button.Text = "主食";
            this.food_button.UseVisualStyleBackColor = true;
            this.food_button.Click += new System.EventHandler(this.food_button_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.drink_button);
            this.Controls.Add(this.food_button);
            this.Name = "Form2";
            this.Text = "選擇食物種類";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button drink_button;
        private System.Windows.Forms.Button food_button;
    }
}