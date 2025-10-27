using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Storage;
using ZXing.Net.Maui;
using ZXing.Net.Maui.Controls;
using ZXing;
using ZXing.Common;
using System.Drawing;
using System.Drawing.Imaging;

namespace BigIslandBarcode
{
    public partial class QRGeneratorPage : ContentPage
    {
        private string currentQRText = "";

        public QRGeneratorPage()
        {
            InitializeComponent();
        }

        private async void GenerateQRCode_Clicked(object sender, EventArgs e)
        {
            var text = TextInput.Text?.Trim();
            
            if (string.IsNullOrEmpty(text))
            {
                await DisplayAlert("Error", "Please enter some text to generate QR code.", "OK");
                return;
            }

            currentQRText = text;
            QRCodeGenerator.Value = text;
            QRCodeFrame.IsVisible = true;
            StatusLabel.IsVisible = false;
        }

        private async void SaveToGallery_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(currentQRText))
                {
                    await DisplayAlert("Error", "Please generate a QR code first.", "OK");
                    return;
                }

                // Show instructions to manually save
                await DisplayAlert("Save Instructions", 
                    "To save the QR code:\n\n" +
                    "1. Take a screenshot of this QR code\n" +
                    "2. Crop the image to show only the QR code\n" +
                    "3. Save it to your photo gallery\n\n" +
                    "This feature will be automated in the next update!", 
                    "OK");
                
                ShowStatusMessage("Please take a screenshot to save the QR code", true);
            }
            catch (Exception ex)
            {
                ShowStatusMessage($"Error: {ex.Message}", false);
            }
        }

        private async void ShareQRCode_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(currentQRText))
                {
                    await DisplayAlert("Error", "Please generate a QR code first.", "OK");
                    return;
                }

                // Show instructions for sharing
                await DisplayAlert("Share Instructions", 
                    "To share the QR code:\n\n" +
                    "1. Take a screenshot of this QR code\n" +
                    "2. Use your device's share function\n" +
                    "3. Select the app you want to share to\n\n" +
                    "This feature will be automated in the next update!", 
                    "OK");
                
                ShowStatusMessage("Please take a screenshot to share the QR code", true);
            }
            catch (Exception ex)
            {
                ShowStatusMessage($"Error: {ex.Message}", false);
            }
        }

        private void ShowStatusMessage(string message, bool isSuccess)
        {
            StatusLabel.Text = message;
            StatusLabel.TextColor = isSuccess ? Microsoft.Maui.Graphics.Colors.Green : Microsoft.Maui.Graphics.Colors.Red;
            StatusLabel.IsVisible = true;
        }
    }
}
