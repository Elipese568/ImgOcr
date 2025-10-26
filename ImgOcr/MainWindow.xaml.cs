using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Windows.Storage.Pickers;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Media.Ocr;
using Windows.Storage;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ImgOcr
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        private StorageFile _src;
        private readonly OcrEngine _ocrEngine;
        public MainWindow()
        {
            this.InitializeComponent();
            _ocrEngine = OcrEngine.TryCreateFromUserProfileLanguages() ?? OcrEngine.TryCreateFromLanguage(OcrEngine.AvailableRecognizerLanguages[0]);
        }

        private void myButton_Click(object sender, RoutedEventArgs e)
        {
        }

        private async void Picker_Click(object sender, RoutedEventArgs e)
        {
            FileOpenPicker picker = new(this.AppWindow.Id);
            picker.FileTypeFilter.Add("*");
            var result = await picker.PickSingleFileAsync();

            if (result == null)
                return;

            _src = await StorageFile.GetFileFromPathAsync(result.Path);
            ImagePresent.Source = new BitmapImage(new(result.Path));
        }
        public async Task<string> DelectTextAsync(StorageFile imageFile)
        {
            using (var inStream = await imageFile.OpenReadAsync())
            {
                // ½âÂëÍ¼Æ¬
                var decoder = await Windows.Graphics.Imaging.BitmapDecoder.CreateAsync(inStream);
                // »ñÈ¡Í¼Ïñ
                var swbmp = await decoder.GetSoftwareBitmapAsync();
                var result = await _ocrEngine.RecognizeAsync(swbmp);
                return result.Text;
            }
        }
        private async void Convert_Click(object sender, RoutedEventArgs e)
        {
            var str = await DelectTextAsync(_src);
            str = str.Replace("  ", "\uABCD").Replace(" ", "").Replace("\uABCD", " ");
            ResultTextBox.Text = str;
        }
    }
}
