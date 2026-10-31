using Microsoft.Gaming.XboxGameBar;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;
using App1;
using Windows.UI.ViewManagement;
using Windows.UI;
using System.Drawing;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace WidgetSampleCS
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class Widget1 : Page
    {
        
        public Widget1()
        {
            this.InitializeComponent();
            
        }
        private async void SelectPNG_Click(Object sender, RoutedEventArgs e)
        {
            FileOpenPicker picker = new FileOpenPicker();
            picker.FileTypeFilter.Add(".png");
            StorageFile file = await picker.PickSingleFileAsync();
            if (file != null)
            {
                setCrosshairImg(file);
                
            }
        }

        public async void hideOrShow(bool whetherToShow)
        {
            if (!whetherToShow)
            {
                try
                {

                    await Dispatcher.RunAsync(
                        Windows.UI.Core.CoreDispatcherPriority.Normal,
                        () =>
                        {
                            menubar.Visibility = Visibility.Collapsed;
                            centerScreenButton.Visibility = Visibility.Collapsed;
                            foundationGrid.Background = null;
                            tipBar.Visibility = Visibility.Collapsed;
                            settingsButton.Visibility = Visibility.Collapsed;
                            settingsPanel.Visibility = Visibility.Collapsed;

                        });

                }
                catch (Exception ex)
                {
                    await Log(ex.ToString());
                }
            }
            else
            {
                try
                {

                    await Dispatcher.RunAsync(
                        Windows.UI.Core.CoreDispatcherPriority.Normal,
                        () =>
                        {
                            menubar.Visibility = Visibility.Visible;
                            centerScreenButton.Visibility = Visibility.Visible;
                            foundationGrid.Background = new SolidColorBrush(Windows.UI.Colors.White);
                            tipBar.Visibility = Visibility.Visible;
                            settingsButton.Visibility = Visibility.Visible;
                        });

                }
                catch (Exception ex)
                {
                    await Log(ex.ToString());
                }
            }
            
        }
        private async Task Log(string message)
        {
                StorageFolder folder =
                    ApplicationData.Current.LocalFolder;

                StorageFile file =
                    await folder.CreateFileAsync(
                        "log.txt",
                        CreationCollisionOption.OpenIfExists);

                await FileIO.AppendTextAsync(
                    file,
                    DateTime.Now.ToString("HH:mm:ss.fff")
                    + " "
                    + message
                    + "\r\n");
            
            step.Text = message.ToString();
            
            
        }

        private async void centerScreenButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var currentApp = Application.Current as App;
                await Dispatcher.RunAsync(
                       Windows.UI.Core.CoreDispatcherPriority.Normal,
                       async () =>
                       {
                           await currentApp.setAsCenter();
                       });
            }
            catch (Exception ex)
            {
                await Log(ex.ToString());
            }
        }

        // 全局用户设置变量
        public int UserFov => (int)Math.Round(fovSlider.Value);
        public Windows.Foundation.Size UserScreenResolution
        {
            get
            {
                switch (resolutionSelector.SelectedIndex)
                {
                    case 0: return new Windows.Foundation.Size(3840, 2160);
                    case 1: return new Windows.Foundation.Size(2560, 1440);
                    default: return new Windows.Foundation.Size(1920, 1080);
                }
            }
        }
        public int UserMagnification => int.Parse(((ComboBoxItem)magnificationSelector.SelectedItem).Content.ToString());
        public int UserZeroingDistance => int.Parse(((ComboBoxItem)zeroingSelector.SelectedItem).Content.ToString());

        //进设置界面
        private void settingsButton_Click(object sender, RoutedEventArgs e)
        {
            settingsPanel.Visibility = Visibility.Visible;
        }

        //回初始页面
        private void SettingsBack_Click(object sender, RoutedEventArgs e)
        {
            settingsPanel.Visibility = Visibility.Collapsed;
        }

        //以传入准心图片设置准心
        public async void setCrosshairImg(StorageFile crosshairFile)
        {
            //缓存图片
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;
            StorageFile imgCache = await localFolder.CreateFileAsync("imgCache.png", CreationCollisionOption.ReplaceExisting);
            await  crosshairFile.CopyAndReplaceAsync(imgCache);

            if (crosshairFile == null) return;
            await Dispatcher.RunAsync(
                        Windows.UI.Core.CoreDispatcherPriority.Normal,
                        async () =>
                        {
                            BitmapImage bitmapImage = new BitmapImage();
                            using (var stream = await crosshairFile.OpenAsync(Windows.Storage.FileAccessMode.Read))
                            {

                                await bitmapImage.SetSourceAsync(stream);
                            }
                            CrosshairIMGplace.Source = bitmapImage;
                            var imgSize = new Windows.Foundation.Size(bitmapImage.PixelWidth, bitmapImage.PixelHeight);
                            alertToSelect.Visibility = Visibility.Collapsed;
                            var appObject = Application.Current as App;
                            appObject.resizeWidget(imgSize);
                        });
            
        }

        //设置预设准心，为默认绿点并创建缓存，下次启动直接读取
        private async void presetSelected(object sender, RoutedEventArgs e)
        {
            MenuFlyoutItem presets = new MenuFlyoutItem();
            presets = sender as MenuFlyoutItem;
            switch (presets.Text)
            {
                case "绿圆点Green Dot":
                    {
                        try
                        {
                            StorageFile GreenDot = await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Assets/defaultCrossHair.png"));
                            setCrosshairImg(GreenDot);
                        }
                        catch (Exception ex)
                        {
                            await Log(ex.ToString());
                        }
                        break;
                    }
                case "Gewehr 98":
                    {

                        setCrosshairImg(getCrossHair(0));
                        break;
                    }
                case "Enfield 1917/M1903":
                    {

                        setCrosshairImg(getCrossHair(1));
                        break;
                    }
                case "Mosin-Nagant/Russian 1895":
                    {

                        setCrosshairImg(getCrossHair(2));
                        break;
                    }
                case "Type 38":
                    {

                        setCrosshairImg(getCrossHair(3));
                        break;
                    }
                case "Ross MKⅢ/SMLE MKⅢ":
                    {

                        setCrosshairImg(getCrossHair(4));
                        break;
                    }
                case "Lebel M1886勒贝尔":
                    {

                        setCrosshairImg(getCrossHair(5));
                        break;
                    }
                case "Carcano M91卡尔卡诺":
                    {

                        setCrosshairImg(getCrossHair(6));
                        break;
                    }
                case "Gewehr M95":
                    {

                        setCrosshairImg(getCrossHair(7));
                        break;
                    }
                case "Russian 1895 Trench壕沟":
                    {

                        setCrosshairImg(getCrossHair(8));
                        break;
                    }
                case "Martini - Henry马提尼":
                    {

                        setCrosshairImg(getCrossHair(9));
                        break;
                    }
                case "Vetterli-Vitali M1870维塔利":
                    {

                        setCrosshairImg(getCrossHair(10));
                        break;
                    }

                default:
                    {
                        await Log("未找到目标准心预设，使用默认");
                        try
                        {
                            StorageFile GreenDot = await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Assets/defaultCrossHair.png"));
                            setCrosshairImg(GreenDot);
                        }
                        catch (Exception ex)
                        {
                            await Log(ex.ToString());
                        }
                        break;
                    }
            }
            
        }
        //TODO：根据传入参数调用dll生成对应枪械和参数的准心
        public Windows.Storage.StorageFile getCrossHair(byte presets)
        {

            return new StorageFile();
        }
    }
}
