namespace WinFormsApp1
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
            btnWrite = new Button();
            txtWrite = new TextBox();
            txtRead = new TextBox();
            btnRead = new Button();
            SuspendLayout();
            // 
            // btnWrite
            // 
            btnWrite.Location = new Point(184, 40);
            btnWrite.Name = "btnWrite";
            btnWrite.Size = new Size(94, 29);
            btnWrite.TabIndex = 0;
            btnWrite.Text = "Write";
            btnWrite.UseVisualStyleBackColor = true;
            btnWrite.Click += btnWrite_Click;
            // 
            // txtWrite
            // 
            txtWrite.Location = new Point(22, 40);
            txtWrite.Name = "txtWrite";
            txtWrite.Size = new Size(125, 27);
            txtWrite.TabIndex = 1;
            // 
            // txtRead
            // 
            txtRead.Location = new Point(22, 119);
            txtRead.Name = "txtRead";
            txtRead.Size = new Size(125, 27);
            txtRead.TabIndex = 2;
            // 
            // btnRead
            // 
            btnRead.Location = new Point(184, 119);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(94, 29);
            btnRead.TabIndex = 0;
            btnRead.Text = "Read";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(294, 186);
            Controls.Add(txtRead);
            Controls.Add(txtWrite);
            Controls.Add(btnRead);
            Controls.Add(btnWrite);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnWrite;
        private TextBox txtWrite;
        private TextBox txtRead;
        private Button btnRead;
    }
}
