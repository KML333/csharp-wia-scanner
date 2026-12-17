namespace ScannerApp
{
    partial class ScannerForm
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
            this.deviceLabel = new System.Windows.Forms.Label();
            this.deviceComboBox = new System.Windows.Forms.ComboBox();
            this.refreshButton = new System.Windows.Forms.Button();
            this.checkButton = new System.Windows.Forms.Button();
            this.scanUiButton = new System.Windows.Forms.Button();
            this.resolutionLabel = new System.Windows.Forms.Label();
            this.resolutionComboBox = new System.Windows.Forms.ComboBox();
            this.modeLabel = new System.Windows.Forms.Label();
            this.modeComboBox = new System.Windows.Forms.ComboBox();
            this.brightnessLabel = new System.Windows.Forms.Label();
            this.brightnessTrackBar = new System.Windows.Forms.TrackBar();
            this.contrastLabel = new System.Windows.Forms.Label();
            this.contrastTrackBar = new System.Windows.Forms.TrackBar();
            this.scanButton = new System.Windows.Forms.Button();
            this.infoTextBox = new System.Windows.Forms.TextBox();
            this.scanPictureBox = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.brightnessTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.contrastTrackBar)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.scanPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // deviceLabel
            // 
            this.deviceLabel.AutoSize = true;
            this.deviceLabel.Location = new System.Drawing.Point(16, 20);
            this.deviceLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.deviceLabel.Name = "deviceLabel";
            this.deviceLabel.Size = new System.Drawing.Size(57, 16);
            this.deviceLabel.TabIndex = 0;
            this.deviceLabel.Text = "Scanner";
            // 
            // deviceComboBox
            // 
            this.deviceComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.deviceComboBox.FormattingEnabled = true;
            this.deviceComboBox.Location = new System.Drawing.Point(83, 15);
            this.deviceComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.deviceComboBox.Name = "deviceComboBox";
            this.deviceComboBox.Size = new System.Drawing.Size(265, 24);
            this.deviceComboBox.TabIndex = 1;
            // 
            // refreshButton
            // 
            this.refreshButton.Location = new System.Drawing.Point(357, 14);
            this.refreshButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Size = new System.Drawing.Size(100, 28);
            this.refreshButton.TabIndex = 2;
            this.refreshButton.Text = "Refresh";
            this.refreshButton.UseVisualStyleBackColor = true;
            // 
            // checkButton
            // 
            this.checkButton.Location = new System.Drawing.Point(465, 14);
            this.checkButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkButton.Name = "checkButton";
            this.checkButton.Size = new System.Drawing.Size(127, 28);
            this.checkButton.TabIndex = 3;
            this.checkButton.Text = "Check scanner";
            this.checkButton.UseVisualStyleBackColor = true;
            // 
            // scanUiButton
            // 
            this.scanUiButton.Location = new System.Drawing.Point(600, 14);
            this.scanUiButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.scanUiButton.Name = "scanUiButton";
            this.scanUiButton.Size = new System.Drawing.Size(120, 28);
            this.scanUiButton.TabIndex = 4;
            this.scanUiButton.Text = "Scan with UI";
            this.scanUiButton.UseVisualStyleBackColor = true;
            // 
            // resolutionLabel
            // 
            this.resolutionLabel.AutoSize = true;
            this.resolutionLabel.Location = new System.Drawing.Point(68, 55);
            this.resolutionLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.resolutionLabel.Name = "resolutionLabel";
            this.resolutionLabel.Size = new System.Drawing.Size(29, 16);
            this.resolutionLabel.TabIndex = 5;
            this.resolutionLabel.Text = "DPI";
            // 
            // resolutionComboBox
            // 
            this.resolutionComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.resolutionComboBox.FormattingEnabled = true;
            this.resolutionComboBox.Items.AddRange(new object[] {
            "75",
            "100",
            "150",
            "200",
            "300",
            "600"});
            this.resolutionComboBox.Location = new System.Drawing.Point(36, 75);
            this.resolutionComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.resolutionComboBox.Name = "resolutionComboBox";
            this.resolutionComboBox.Size = new System.Drawing.Size(92, 24);
            this.resolutionComboBox.TabIndex = 6;
            // 
            // modeLabel
            // 
            this.modeLabel.AutoSize = true;
            this.modeLabel.Location = new System.Drawing.Point(243, 55);
            this.modeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.modeLabel.Name = "modeLabel";
            this.modeLabel.Size = new System.Drawing.Size(42, 16);
            this.modeLabel.TabIndex = 7;
            this.modeLabel.Text = "Mode";
            // 
            // modeComboBox
            // 
            this.modeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.modeComboBox.FormattingEnabled = true;
            this.modeComboBox.Items.AddRange(new object[] {
            "1-bit",
            "Grayscale",
            "Color"});
            this.modeComboBox.Location = new System.Drawing.Point(191, 75);
            this.modeComboBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.modeComboBox.Name = "modeComboBox";
            this.modeComboBox.Size = new System.Drawing.Size(132, 24);
            this.modeComboBox.TabIndex = 8;
            // 
            // brightnessLabel
            // 
            this.brightnessLabel.AutoSize = true;
            this.brightnessLabel.Location = new System.Drawing.Point(400, 64);
            this.brightnessLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.brightnessLabel.Name = "brightnessLabel";
            this.brightnessLabel.Size = new System.Drawing.Size(70, 16);
            this.brightnessLabel.TabIndex = 9;
            this.brightnessLabel.Text = "Brightness";
            // 
            // brightnessTrackBar
            // 
            this.brightnessTrackBar.Location = new System.Drawing.Point(477, 55);
            this.brightnessTrackBar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.brightnessTrackBar.Maximum = 1000;
            this.brightnessTrackBar.Minimum = -1000;
            this.brightnessTrackBar.Name = "brightnessTrackBar";
            this.brightnessTrackBar.Size = new System.Drawing.Size(200, 56);
            this.brightnessTrackBar.TabIndex = 10;
            this.brightnessTrackBar.TickFrequency = 200;
            // 
            // contrastLabel
            // 
            this.contrastLabel.AutoSize = true;
            this.contrastLabel.Location = new System.Drawing.Point(693, 64);
            this.contrastLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.contrastLabel.Name = "contrastLabel";
            this.contrastLabel.Size = new System.Drawing.Size(56, 16);
            this.contrastLabel.TabIndex = 11;
            this.contrastLabel.Text = "Contrast";
            // 
            // contrastTrackBar
            // 
            this.contrastTrackBar.Location = new System.Drawing.Point(760, 55);
            this.contrastTrackBar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.contrastTrackBar.Maximum = 1000;
            this.contrastTrackBar.Minimum = -1000;
            this.contrastTrackBar.Name = "contrastTrackBar";
            this.contrastTrackBar.Size = new System.Drawing.Size(200, 56);
            this.contrastTrackBar.TabIndex = 12;
            this.contrastTrackBar.TickFrequency = 200;
            // 
            // scanButton
            // 
            this.scanButton.Location = new System.Drawing.Point(492, 136);
            this.scanButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.scanButton.Name = "scanButton";
            this.scanButton.Size = new System.Drawing.Size(100, 28);
            this.scanButton.TabIndex = 13;
            this.scanButton.Text = "Scan";
            this.scanButton.UseVisualStyleBackColor = true;
            // 
            // infoTextBox
            // 
            this.infoTextBox.Location = new System.Drawing.Point(16, 117);
            this.infoTextBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.infoTextBox.Multiline = true;
            this.infoTextBox.Name = "infoTextBox";
            this.infoTextBox.Size = new System.Drawing.Size(399, 85);
            this.infoTextBox.TabIndex = 14;
            // 
            // scanPictureBox
            // 
            this.scanPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.scanPictureBox.Location = new System.Drawing.Point(16, 215);
            this.scanPictureBox.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.scanPictureBox.Name = "scanPictureBox";
            this.scanPictureBox.Size = new System.Drawing.Size(1167, 569);
            this.scanPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.scanPictureBox.TabIndex = 15;
            this.scanPictureBox.TabStop = false;
            // 
            // ScannerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.scanPictureBox);
            this.Controls.Add(this.infoTextBox);
            this.Controls.Add(this.scanButton);
            this.Controls.Add(this.contrastTrackBar);
            this.Controls.Add(this.contrastLabel);
            this.Controls.Add(this.brightnessTrackBar);
            this.Controls.Add(this.brightnessLabel);
            this.Controls.Add(this.modeComboBox);
            this.Controls.Add(this.modeLabel);
            this.Controls.Add(this.resolutionComboBox);
            this.Controls.Add(this.resolutionLabel);
            this.Controls.Add(this.scanUiButton);
            this.Controls.Add(this.checkButton);
            this.Controls.Add(this.refreshButton);
            this.Controls.Add(this.deviceComboBox);
            this.Controls.Add(this.deviceLabel);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ScannerForm";
            this.Text = "Scanner";
            ((System.ComponentModel.ISupportInitialize)(this.brightnessTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.contrastTrackBar)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.scanPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label deviceLabel;
        private System.Windows.Forms.ComboBox deviceComboBox;
        private System.Windows.Forms.Button refreshButton;
        private System.Windows.Forms.Button checkButton;
        private System.Windows.Forms.Button scanUiButton;
        private System.Windows.Forms.Label resolutionLabel;
        private System.Windows.Forms.ComboBox resolutionComboBox;
        private System.Windows.Forms.Label modeLabel;
        private System.Windows.Forms.ComboBox modeComboBox;
        private System.Windows.Forms.Label brightnessLabel;
        private System.Windows.Forms.TrackBar brightnessTrackBar;
        private System.Windows.Forms.Label contrastLabel;
        private System.Windows.Forms.TrackBar contrastTrackBar;
        private System.Windows.Forms.Button scanButton;
        private System.Windows.Forms.TextBox infoTextBox;
        private System.Windows.Forms.PictureBox scanPictureBox;
    }
}
