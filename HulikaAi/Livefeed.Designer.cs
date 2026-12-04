namespace HulikaAi
{
    partial class Livefeed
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
            this.Navigation = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.pnlCamera = new System.Windows.Forms.Panel();
            this.BrowseButton = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.picCamera = new System.Windows.Forms.PictureBox();
            this.btnStartCamera = new System.Windows.Forms.Button();
            this.btnStopCamera = new System.Windows.Forms.Button();
            this.cmbCameras = new System.Windows.Forms.ComboBox();
            this.btnOpenCatalogue = new System.Windows.Forms.Button();
            this.Navigation.SuspendLayout();
            this.pnlCamera.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).BeginInit();
            this.SuspendLayout();
            // 
            // Navigation
            // 
            this.Navigation.AutoSize = true;
            this.Navigation.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.Navigation.BackColor = System.Drawing.Color.DarkGreen;
            this.Navigation.Controls.Add(this.btnOpenCatalogue);
            this.Navigation.Controls.Add(this.cmbCameras);
            this.Navigation.Controls.Add(this.button1);
            this.Navigation.Controls.Add(this.btnStopCamera);
            this.Navigation.Controls.Add(this.button2);
            this.Navigation.Controls.Add(this.btnStartCamera);
            this.Navigation.Controls.Add(this.pnlCamera);
            this.Navigation.Controls.Add(this.BrowseButton);
            this.Navigation.Dock = System.Windows.Forms.DockStyle.Top;
            this.Navigation.Location = new System.Drawing.Point(0, 0);
            this.Navigation.Margin = new System.Windows.Forms.Padding(4);
            this.Navigation.Name = "Navigation";
            this.Navigation.Size = new System.Drawing.Size(1386, 737);
            this.Navigation.TabIndex = 3;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.ForestGreen;
            this.button2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.button2.Location = new System.Drawing.Point(366, 4);
            this.button2.Margin = new System.Windows.Forms.Padding(0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(133, 123);
            this.button2.TabIndex = 3;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // pnlCamera
            // 
            this.pnlCamera.BackColor = System.Drawing.Color.ForestGreen;
            this.pnlCamera.Controls.Add(this.picCamera);
            this.pnlCamera.Location = new System.Drawing.Point(79, 151);
            this.pnlCamera.Name = "pnlCamera";
            this.pnlCamera.Size = new System.Drawing.Size(1306, 583);
            this.pnlCamera.TabIndex = 2;
            // 
            // BrowseButton
            // 
            this.BrowseButton.BackColor = System.Drawing.Color.ForestGreen;
            this.BrowseButton.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.BrowseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BrowseButton.ForeColor = System.Drawing.SystemColors.ControlText;
            this.BrowseButton.Location = new System.Drawing.Point(224, 4);
            this.BrowseButton.Margin = new System.Windows.Forms.Padding(0);
            this.BrowseButton.Name = "BrowseButton";
            this.BrowseButton.Size = new System.Drawing.Size(133, 123);
            this.BrowseButton.TabIndex = 1;
            this.BrowseButton.UseVisualStyleBackColor = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.ForestGreen;
            this.button1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.button1.Location = new System.Drawing.Point(79, 4);
            this.button1.Margin = new System.Windows.Forms.Padding(0);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(133, 123);
            this.button1.TabIndex = 4;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // picCamera
            // 
            this.picCamera.BackColor = System.Drawing.Color.Black;
            this.picCamera.Location = new System.Drawing.Point(121, 52);
            this.picCamera.Name = "picCamera";
            this.picCamera.Size = new System.Drawing.Size(434, 296);
            this.picCamera.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCamera.TabIndex = 0;
            this.picCamera.TabStop = false;
            // 
            // btnStartCamera
            // 
            this.btnStartCamera.Location = new System.Drawing.Point(804, 81);
            this.btnStartCamera.Name = "btnStartCamera";
            this.btnStartCamera.Size = new System.Drawing.Size(75, 23);
            this.btnStartCamera.TabIndex = 1;
            this.btnStartCamera.Text = "sstarrrt";
            this.btnStartCamera.UseVisualStyleBackColor = true;
            this.btnStartCamera.Click += new System.EventHandler(this.btnStartCamera_Click);
            // 
            // btnStopCamera
            // 
            this.btnStopCamera.Location = new System.Drawing.Point(692, 81);
            this.btnStopCamera.Name = "btnStopCamera";
            this.btnStopCamera.Size = new System.Drawing.Size(75, 23);
            this.btnStopCamera.TabIndex = 2;
            this.btnStopCamera.Text = "stoppp";
            this.btnStopCamera.UseVisualStyleBackColor = true;
            this.btnStopCamera.Click += new System.EventHandler(this.btnStopCamera_Click);
            // 
            // cmbCameras
            // 
            this.cmbCameras.FormattingEnabled = true;
            this.cmbCameras.Location = new System.Drawing.Point(948, 81);
            this.cmbCameras.Name = "cmbCameras";
            this.cmbCameras.Size = new System.Drawing.Size(121, 24);
            this.cmbCameras.TabIndex = 3;
            // 
            // btnOpenCatalogue
            // 
            this.btnOpenCatalogue.Location = new System.Drawing.Point(549, 52);
            this.btnOpenCatalogue.Name = "btnOpenCatalogue";
            this.btnOpenCatalogue.Size = new System.Drawing.Size(110, 75);
            this.btnOpenCatalogue.TabIndex = 5;
            this.btnOpenCatalogue.Text = "RECORDINGS CATALOGUE";
            this.btnOpenCatalogue.UseVisualStyleBackColor = true;
            this.btnOpenCatalogue.Click += new System.EventHandler(this.btnOpenCatalogue_Click);
            // 
            // Livefeed
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.ForestGreen;
            this.ClientSize = new System.Drawing.Size(1386, 734);
            this.Controls.Add(this.Navigation);
            this.Name = "Livefeed";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Livefeed_Load);
            this.Navigation.ResumeLayout(false);
            this.pnlCamera.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCamera)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel Navigation;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel pnlCamera;
        private System.Windows.Forms.Button BrowseButton;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmbCameras;
        private System.Windows.Forms.Button btnStopCamera;
        private System.Windows.Forms.Button btnStartCamera;
        private System.Windows.Forms.PictureBox picCamera;
        private System.Windows.Forms.Button btnOpenCatalogue;
    }
}

