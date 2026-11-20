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
using System.Runtime.InteropServices;
using Windows.ApplicationModel;
using System.Text.Json;
using System.Diagnostics;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409
//写入json的用户设置结构体，点击返回按钮时写入
public class userSettings
{
    public ushort userScreenHeight{get;set;}
    public ushort userFov{get;set;}
    public ushort userEnlargement{ get; set; }
    public ushort userZeroIn{get;set; }
}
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
                //缓存图片
                StorageFolder localFolder = ApplicationData.Current.LocalFolder;
                StorageFile imgCache = await localFolder.CreateFileAsync("imgCache.png", CreationCollisionOption.ReplaceExisting);
                await file.CopyAndReplaceAsync(imgCache);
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
                            alertToSelect.Visibility = Visibility.Collapsed;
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
                Debug.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff")+ " "+ message+ "\r\n");
            
            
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

        // 全局变量存储设备数据
        public ushort UserFov => (ushort)Math.Round(fovSlider.Value);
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
        public ushort UserMagnification => (ushort)int.Parse(((ComboBoxItem)magnificationSelector.SelectedItem).Content.ToString());
        public ushort UserZeroingDistance =>(ushort) int.Parse(((ComboBoxItem)zeroingSelector.SelectedItem).Content.ToString());

        //进设置界面
        private void settingsButton_Click(object sender, RoutedEventArgs e)
        {
            settingsPanel.Visibility = Visibility.Visible;
        }
        //返回前把修改过的用户设置写入json
        private async void SettingsBack_Click(object sender, RoutedEventArgs e)
        {
            userSettings settings =new userSettings();
            //全局变量在上面
            settings.userFov = UserFov;
            settings.userZeroIn = UserZeroingDistance;
            settings.userEnlargement=UserMagnification;
            settings.userScreenHeight=(ushort)UserScreenResolution.Height;
            string jsonStringToWrite = JsonSerializer.Serialize(settings);
            try
            {
                StorageFolder localFolder = ApplicationData.Current.LocalFolder;
                StorageFile jsonTowrite = await localFolder.CreateFileAsync("settings.json", CreationCollisionOption.ReplaceExisting);
                await FileIO.WriteTextAsync(jsonTowrite, jsonStringToWrite);

            }
            catch (Exception ex){ await Log("在写入配置文件时失败" + ex.ToString()); }
            settingsPanel.Visibility = Visibility.Collapsed;
        }

        //以传入准心图片设置准心
        public async void setCrosshairImg(StorageFile crosshairFile)
        {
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
        public async void presetSelected(object sender, RoutedEventArgs e)
        {
            MenuFlyoutItem presets= sender as MenuFlyoutItem;
            switch (presets.Text)
            {
                case "绿圆点Green Dot":
                    //文件操作放进setCrossHair会闪退不知为何
                    StorageFile greenDot = await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Assets/defaultCrossHair.png"));
                    StorageFolder localFolder=ApplicationData.Current.LocalFolder;
                    StorageFile imgCache = await localFolder.CreateFileAsync("imgCache.png", CreationCollisionOption.ReplaceExisting);
                    await greenDot.CopyAndReplaceAsync(imgCache);
                    setCrosshairImg(greenDot);
                    break;
                default:
                    setCrosshairImg(await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Assets/defaultCrossHair.png")));
                    break;
            }
        }
        //加载应用包中dll得到指针
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr LoadPackagedLibrary(string lpLibFileName, int Reserved);
        //从dll指针找到函数指针
        [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
        private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);
        //对应函数的类型
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate int generatePNG(ushort screenHeight, ushort Fov, ushort zeroinDistance, double enlargement, [MarshalAs(UnmanagedType.LPUTF8Str)] string gunName);//将string转为空字符结尾的utf8字符串传给c

    }
}
