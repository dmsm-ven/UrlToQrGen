using Microsoft.Win32;
using QRCoder;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using Wpf.Ui.Controls;

namespace UrlToQrGen;

public partial class MainWindow : FluentWindow
{
    private BitmapSource? _qrBitmap;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void CreateQr_Click(object sender, RoutedEventArgs e)
    {
        string url = UrlTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(url))
        {
            System.Windows.MessageBox.Show(
                "Enter a URL first.",
                "QR Code Generator",
                System.Windows.MessageBoxButton.OK,
                MessageBoxImage.Information);
            UrlTextBox.Focus();
            return;
        }

        using var generator = new QRCodeGenerator();
        using var data = generator.CreateQrCode(
            url,
            QRCodeGenerator.ECCLevel.Q);

        var qrCode = new PngByteQRCode(data);
        byte[] pngBytes = qrCode.GetGraphic(10);

        using var stream = new MemoryStream(pngBytes);

        var bitmap = new BitmapImage();
        bitmap.BeginInit();
        bitmap.CacheOption = BitmapCacheOption.OnLoad;
        bitmap.StreamSource = stream;
        bitmap.EndInit();
        bitmap.Freeze();

        _qrBitmap = bitmap;
        QrImage.Source = _qrBitmap;
        EmptyStateText.Visibility = Visibility.Collapsed;
    }

    private void QrImage_MouseRightButtonUp(
        object sender,
        System.Windows.Input.MouseButtonEventArgs e)
    {
        if (_qrBitmap is null)
            return;

        var menu = new System.Windows.Controls.ContextMenu();

        var saveItem = new System.Windows.Controls.MenuItem
        {
            Header = "Сохранить в файл"
        };

        saveItem.Click += (_, _) => SaveQr();

        menu.Items.Add(saveItem);

        QrImage.ContextMenu = menu;
        menu.IsOpen = true;

        e.Handled = true;
    }

    private void SaveQr()
    {
        if (_qrBitmap is null)
            return;

        var dialog = new SaveFileDialog
        {
            Filter = "PNG Image (*.png)|*.png",
            DefaultExt = ".png",
            FileName = "qrcode.png"
        };

        if (dialog.ShowDialog() != true)
            return;

        using var stream = new FileStream(
            dialog.FileName,
            FileMode.Create);

        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(_qrBitmap));
        encoder.Save(stream);
    }
}
