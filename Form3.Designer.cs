
namespace discreteProject
{
    partial class Form3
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
            this.character = new System.Windows.Forms.RadioButton();
            this.number = new System.Windows.Forms.RadioButton();
            this.input = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.entrbtn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.bck = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Perpetua Titling MT", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(105, 45);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(392, 44);
            this.label1.TabIndex = 0;
            this.label1.Text = "Select type of input:";
            // 
            // character
            // 
            this.character.AutoSize = true;
            this.character.Font = new System.Drawing.Font("Papyrus", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.character.Location = new System.Drawing.Point(527, 49);
            this.character.Name = "character";
            this.character.Size = new System.Drawing.Size(196, 35);
            this.character.TabIndex = 1;
            this.character.TabStop = true;
            this.character.Text = "Character input";
            this.character.UseVisualStyleBackColor = true;
            // 
            // number
            // 
            this.number.AutoSize = true;
            this.number.Font = new System.Drawing.Font("Papyrus", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.number.Location = new System.Drawing.Point(759, 49);
            this.number.Name = "number";
            this.number.Size = new System.Drawing.Size(174, 35);
            this.number.TabIndex = 2;
            this.number.TabStop = true;
            this.number.Text = "Numeric input";
            this.number.UseVisualStyleBackColor = true;
            // 
            // input
            // 
            this.input.Font = new System.Drawing.Font("Modern No. 20", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.input.Location = new System.Drawing.Point(272, 144);
            this.input.Name = "input";
            this.input.Size = new System.Drawing.Size(189, 34);
            this.input.TabIndex = 3;
            this.input.Text = "Enter inputs:";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(457, 144);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(282, 34);
            this.textBox1.TabIndex = 4;
            // 
            // entrbtn
            // 
            this.entrbtn.BackColor = System.Drawing.Color.Thistle;
            this.entrbtn.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.entrbtn.Font = new System.Drawing.Font("Modern No. 20", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.entrbtn.Location = new System.Drawing.Point(791, 135);
            this.entrbtn.Name = "entrbtn";
            this.entrbtn.Size = new System.Drawing.Size(121, 45);
            this.entrbtn.TabIndex = 5;
            this.entrbtn.Text = "ENTER";
            this.entrbtn.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Thistle;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Modern No. 20", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(457, 560);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(220, 65);
            this.button1.TabIndex = 6;
            this.button1.Text = "SORT";
            this.button1.UseVisualStyleBackColor = false;
            // 
            // bck
            // 
            this.bck.BackColor = System.Drawing.Color.Thistle;
            this.bck.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.bck.Font = new System.Drawing.Font("Modern No. 20", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bck.Location = new System.Drawing.Point(26, 560);
            this.bck.Name = "bck";
            this.bck.Size = new System.Drawing.Size(143, 65);
            this.bck.TabIndex = 7;
            this.bck.Text = "BACK";
            this.bck.UseVisualStyleBackColor = false;
            this.bck.Click += new System.EventHandler(this.bck_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Thistle;
            this.ClientSize = new System.Drawing.Size(1154, 637);
            this.Controls.Add(this.bck);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.entrbtn);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.input);
            this.Controls.Add(this.number);
            this.Controls.Add(this.character);
            this.Controls.Add(this.label1);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.RadioButton character;
        private System.Windows.Forms.RadioButton number;
        private System.Windows.Forms.Label input;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button entrbtn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button bck;
    }
}