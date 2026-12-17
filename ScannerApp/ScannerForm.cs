using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace ScannerApp
{
    public partial class ScannerForm : Form
    {
        private List<string> scannerIds = new List<string>();
        public ScannerForm()
        {
            InitializeComponent();

            resolutionComboBox.SelectedIndex = 2;
            modeComboBox.SelectedIndex = 2;

            scanButton.Click += ScanButton_Click;
            refreshButton.Click += RefreshButton_Click;
            checkButton.Click += CheckButton_Click;
            scanUiButton.Click += ScanUiButton_Click;

            RefreshScanners();
        }

        private void ScanButton_Click(object sender, EventArgs e)
        {
            int dpi = int.Parse(resolutionComboBox.Text);

            int intent = 1;
            if (modeComboBox.SelectedIndex == 0)
            {
                intent = 4;
            }
            if (modeComboBox.SelectedIndex == 1)
            {
                intent = 2;
            }

            Image image = WiaScanner.ScanWithoutUI(GetSelectedDeviceId(), dpi, intent,
                brightnessTrackBar.Value, contrastTrackBar.Value);

            if (image == null)
            {
                MessageBox.Show("Select a scanner first.");
                return;
            }

            ShowImage(image);
        }

        private void RefreshScanners()
        {
            deviceComboBox.Items.Clear();
            scannerIds.Clear();
            infoTextBox.Clear();

            dynamic manager = Activator.CreateInstance(
                Type.GetTypeFromProgID("WIA.DeviceManager"));

            foreach (dynamic info in manager.DeviceInfos)
            {
                if (info.Type == 1)
                {
                    deviceComboBox.Items.Add(info.Properties["Name"].Value.ToString());
                    scannerIds.Add(info.DeviceID);
                }
            }

            if (scannerIds.Count == 0)
            {
                MessageBox.Show("No scanners found.");
                return;
            }

            deviceComboBox.SelectedIndex = 0;
        }

        private void RefreshButton_Click(object sender, EventArgs e)
        {
            RefreshScanners();
        }

        private void CheckButton_Click(object sender, EventArgs e)
        {
            string deviceId = GetSelectedDeviceId();

            if (deviceId == "")
            {
                MessageBox.Show("Select a scanner first.");
                return;
            }

            infoTextBox.Clear();

            dynamic manager = Activator.CreateInstance(
                Type.GetTypeFromProgID("WIA.DeviceManager"));

            foreach (dynamic info in manager.DeviceInfos)
            {
                if (info.DeviceID == deviceId)
                {
                    dynamic device = info.Connect();

                    foreach (dynamic property in device.Properties)
                    {
                        infoTextBox.AppendText(property.Name + ": " +
                            property.Value + Environment.NewLine);
                    }

                    return;
                }
            }

            MessageBox.Show("Scanner not found.");
        }

        private void ScanUiButton_Click(object sender, EventArgs e)
        {
            if (GetSelectedDeviceId() == "")
            {
                MessageBox.Show("Select a scanner first.");
                return;
            }

            dynamic dialog = Activator.CreateInstance(
                Type.GetTypeFromProgID("WIA.CommonDialog"));

            dynamic file = dialog.ShowAcquireImage();

            if (file != null)
            {
                ShowImage(WiaScanner.ToImage(file));
            }
        }

        private string GetSelectedDeviceId()
        {
            int index = deviceComboBox.SelectedIndex;

            if (index == -1)
            {
                return "";
            }

            return scannerIds[index];
        }

        private void ShowImage(Image image)
        {
            if (scanPictureBox.Image != null)
            {
                scanPictureBox.Image.Dispose();
            }

            scanPictureBox.Image = image;
        }
    }
}
