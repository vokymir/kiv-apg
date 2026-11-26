namespace VoronoiStippling
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            pictureBox1 = new PictureBox();
            lloydBT = new Button();
            bgBT = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(3, 34);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(601, 601);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lloydBT
            // 
            lloydBT.Location = new Point(3, 5);
            lloydBT.Name = "lloydBT";
            lloydBT.Size = new Size(75, 23);
            lloydBT.TabIndex = 1;
            lloydBT.Text = "Stipple";
            lloydBT.UseVisualStyleBackColor = true;
            lloydBT.Click += stipplingBT_Click;
            // 
            // bgBT
            // 
            bgBT.Location = new Point(509, 5);
            bgBT.Name = "bgBT";
            bgBT.Size = new Size(95, 23);
            bgBT.TabIndex = 2;
            bgBT.Text = "Background";
            bgBT.UseVisualStyleBackColor = true;
            bgBT.Click += bgBT_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(610, 640);
            Controls.Add(bgBT);
            Controls.Add(lloydBT);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button lloydBT;
        private Button bgBT;
    }
}
