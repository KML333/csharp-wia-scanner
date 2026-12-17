using System;
using System.Drawing;
using System.IO;

namespace ScannerApp
{
    static class WiaScanner
    {
        public static Image ScanWithoutUI(string deviceId, int dpi, int intent, int brightness, int contrast)
        {
            dynamic manager = Activator.CreateInstance(Type.GetTypeFromProgID("WIA.DeviceManager"));
            dynamic device = null;

            foreach (dynamic info in manager.DeviceInfos)
            {
                if (info.DeviceID == deviceId)
                {
                    device = info.Connect();
                }
            }

            if (device == null)
            {
                return null;
            }

            dynamic item = device.Items[1];

            SetProperty(item, 6146, intent);
            SetProperty(item, 6147, dpi);
            SetProperty(item, 6148, dpi);
            SetProperty(item, 6151, dpi * 827 / 100);
            SetProperty(item, 6152, dpi * 1169 / 100);
            SetProperty(item, 6154, brightness);
            SetProperty(item, 6155, contrast);

            dynamic file = item.Transfer("{B96B3CAB-0728-11D3-9D7B-0000F81EF32E}");
            return ToImage(file);
        }

        public static Image ToImage(dynamic file)
        {
            byte[] bytes = file.FileData.BinaryData;
            return Image.FromStream(new MemoryStream(bytes));
        }

        private static void SetProperty(dynamic item, int id, int value)
        {
            foreach (dynamic property in item.Properties)
            {
                if (property.PropertyID == id)
                {
                    property.Value = value;
                }
            }
        }
    }
}
