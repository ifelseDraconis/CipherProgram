namespace CipherMake
{
    partial class CipherForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CipherForm));
            picSssh = new PictureBox();
            btnUnseal = new Button();
            txtInput = new TextBox();
            txtOutput = new TextBox();
            lblInput = new Label();
            lblOutput = new Label();
            ((System.ComponentModel.ISupportInitialize)picSssh).BeginInit();
            SuspendLayout();
            // 
            // picSssh
            // 
            picSssh.BackgroundImageLayout = ImageLayout.None;
            picSssh.Image = (Image)resources.GetObject("picSssh.Image");
            picSssh.Location = new Point(265, 39);
            picSssh.Name = "picSssh";
            picSssh.Size = new Size(320, 364);
            picSssh.SizeMode = PictureBoxSizeMode.CenterImage;
            picSssh.TabIndex = 1;
            picSssh.TabStop = false;
            picSssh.Click += picSssh_Click;
            // 
            // btnUnseal
            // 
            btnUnseal.Location = new Point(42, 230);
            btnUnseal.Name = "btnUnseal";
            btnUnseal.Size = new Size(75, 23);
            btnUnseal.TabIndex = 3;
            btnUnseal.Text = "Decode";
            btnUnseal.UseVisualStyleBackColor = true;
            btnUnseal.Click += btnUnseal_Click;
            // 
            // txtInput
            // 
            txtInput.Location = new Point(36, 81);
            txtInput.Name = "txtInput";
            txtInput.Size = new Size(181, 23);
            txtInput.TabIndex = 4;
            // 
            // txtOutput
            // 
            txtOutput.Location = new Point(36, 159);
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(181, 23);
            txtOutput.TabIndex = 5;
            // 
            // lblInput
            // 
            lblInput.AutoSize = true;
            lblInput.Location = new Point(38, 62);
            lblInput.Name = "lblInput";
            lblInput.Size = new Size(35, 15);
            lblInput.TabIndex = 6;
            lblInput.Text = "Input";
            // 
            // lblOutput
            // 
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(38, 141);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(45, 15);
            lblOutput.TabIndex = 7;
            lblOutput.Text = "Output";
            lblOutput.Click += label2_Click;
            // 
            // CipherForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(585, 450);
            Controls.Add(lblOutput);
            Controls.Add(lblInput);
            Controls.Add(txtOutput);
            Controls.Add(txtInput);
            Controls.Add(btnUnseal);
            Controls.Add(picSssh);
            Name = "CipherForm";
            Text = "Encrypt Here!";
            Load += CipherForm_Load;
            ((System.ComponentModel.ISupportInitialize)picSssh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private PictureBox picSssh;
        private Button btnUnseal;
        private TextBox txtInput;
        private TextBox txtOutput;
        private Label lblInput;
        private Label lblOutput;
    }
}
