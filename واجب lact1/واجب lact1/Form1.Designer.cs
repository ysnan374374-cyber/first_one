namespace واجب_lact1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.button1 = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.rdioburger = new System.Windows.Forms.RadioButton();
            this.rdiopizza = new System.Windows.Forms.RadioButton();
            this.rdiochicken = new System.Windows.Forms.RadioButton();
            this.rdioprost = new System.Windows.Forms.RadioButton();
            this.checkdrink = new System.Windows.Forms.CheckBox();
            this.checkfries = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(482, 272);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(134, 42);
            this.button1.TabIndex = 0;
            this.button1.Text = "حساب السعر";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(440, 339);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.Size = new System.Drawing.Size(216, 76);
            this.textBox1.TabIndex = 1;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // rdioburger
            // 
            this.rdioburger.AutoSize = true;
            this.rdioburger.Location = new System.Drawing.Point(242, 80);
            this.rdioburger.Name = "rdioburger";
            this.rdioburger.Size = new System.Drawing.Size(105, 24);
            this.rdioburger.TabIndex = 2;
            this.rdioburger.TabStop = true;
            this.rdioburger.Text = "BURGER";
            this.rdioburger.UseVisualStyleBackColor = true;
            this.rdioburger.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // rdiopizza
            // 
            this.rdiopizza.AutoSize = true;
            this.rdiopizza.Location = new System.Drawing.Point(242, 135);
            this.rdiopizza.Name = "rdiopizza";
            this.rdiopizza.Size = new System.Drawing.Size(80, 24);
            this.rdiopizza.TabIndex = 3;
            this.rdiopizza.TabStop = true;
            this.rdiopizza.Text = "PIZZA";
            this.rdiopizza.UseVisualStyleBackColor = true;
            // 
            // rdiochicken
            // 
            this.rdiochicken.AutoSize = true;
            this.rdiochicken.Location = new System.Drawing.Point(242, 193);
            this.rdiochicken.Name = "rdiochicken";
            this.rdiochicken.Size = new System.Drawing.Size(105, 24);
            this.rdiochicken.TabIndex = 4;
            this.rdiochicken.TabStop = true;
            this.rdiochicken.Text = "CHICKEN";
            this.rdiochicken.UseVisualStyleBackColor = true;
            // 
            // rdioprost
            // 
            this.rdioprost.AutoSize = true;
            this.rdioprost.Location = new System.Drawing.Point(242, 249);
            this.rdioprost.Name = "rdioprost";
            this.rdioprost.Size = new System.Drawing.Size(88, 24);
            this.rdioprost.TabIndex = 5;
            this.rdioprost.TabStop = true;
            this.rdioprost.Text = "PROST";
            this.rdioprost.UseVisualStyleBackColor = true;
            // 
            // checkdrink
            // 
            this.checkdrink.AutoSize = true;
            this.checkdrink.Location = new System.Drawing.Point(681, 80);
            this.checkdrink.Name = "checkdrink";
            this.checkdrink.Size = new System.Drawing.Size(85, 24);
            this.checkdrink.TabIndex = 6;
            this.checkdrink.Text = "DRINK";
            this.checkdrink.UseVisualStyleBackColor = true;
            // 
            // checkfries
            // 
            this.checkfries.AutoSize = true;
            this.checkfries.Location = new System.Drawing.Point(681, 135);
            this.checkfries.Name = "checkfries";
            this.checkfries.Size = new System.Drawing.Size(84, 24);
            this.checkfries.TabIndex = 7;
            this.checkfries.Text = "FRIES";
            this.checkfries.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(449, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 20);
            this.label1.TabIndex = 8;
            this.label1.Text = "اهلا وسهلا بكم في مطعمنا المتواضع";
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(453, 153);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(176, 26);
            this.textBox2.TabIndex = 9;
            this.textBox2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox2_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(505, 119);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(60, 20);
            this.label2.TabIndex = 10;
            this.label2.Text = "حدد الكميه";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(1096, 585);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.checkfries);
            this.Controls.Add(this.checkdrink);
            this.Controls.Add(this.rdioprost);
            this.Controls.Add(this.rdiochicken);
            this.Controls.Add(this.rdiopizza);
            this.Controls.Add(this.rdioburger);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.button1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.RadioButton rdioburger;
        private System.Windows.Forms.RadioButton rdiopizza;
        private System.Windows.Forms.RadioButton rdiochicken;
        private System.Windows.Forms.RadioButton rdioprost;
        private System.Windows.Forms.CheckBox checkdrink;
        private System.Windows.Forms.CheckBox checkfries;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label2;
    }
}

