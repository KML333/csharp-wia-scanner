using System;
using System.Drawing;
using System.Windows.Forms;

namespace ScannerApp
{
    public partial class ScannerForm : Form
    {
        public ScannerForm()
        {
            InitializeComponent();

            resolutionComboBox.SelectedIndex = 2;
            modeComboBox.SelectedIndex = 2;

            scanButton.Click += ScanButton_Click;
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

        // Colleague's part - temporary versions, he replaces them.

        private string GetSelectedDeviceId()
        {
            dynamic manager = Activator.CreateInstance(Type.GetTypeFromProgID("WIA.DeviceManager"));
            foreach (dynamic info in manager.DeviceInfos)
            {
                return info.DeviceID;
            }
            return "";
        }

        private void ShowImage(Image image)
        {
            scanPictureBox.Image = image;
        }
    }
}
