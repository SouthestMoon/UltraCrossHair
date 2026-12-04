using App1;
using Microsoft.Gaming.XboxGameBar;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.WindowsRuntime;
using System.ServiceModel.Channels;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.ApplicationModel;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Foundation.Diagnostics;
using Windows.Storage;
using Windows.Storage.Pickers;
using Windows.UI;
using Windows.UI.ViewManagement;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Media.Imaging;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409


//静态类用于初始化委托
public static class initialDllDelegate
{
    //加载应用包中dll得到指针
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr LoadPackagedLibrary(string lpLibFileName, int Reserved);
    //从dll指针找到函数指针
    [DllImport("kernel32.dll", CharSet = CharSet.Ansi)]
    private static extern IntPtr GetProcAddress(IntPtr hModule, string procName);
    //更改当前工作目录
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool SetCurrentDirectory(string lpPathName);
    //对应函数的类型
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
    public delegate int generatePNG(ushort screenHeight, ushort Fov, ushort zeroinDistance, double enlargement, [MarshalAs(UnmanagedType.LPUTF8Str)] string gunName);//将string转为空字符结尾的utf8字符串传给c
  
    private static readonly IntPtr hModule;
    public static readonly generatePNG generatePNG_Function;

    //静态构造函数
    static initialDllDelegate()
    {
        try
        {
            SetCurrentDirectory(ApplicationData.Current.LocalFolder.Path);
            hModule = LoadPackagedLibrary("bf1Bullet.dll", 0);

            if (hModule == IntPtr.Zero)
            {
                Debug.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + "DLL 加载失败" + "\r\n");
                throw new Exception("DLL 加载失败");
            }

            IntPtr funcPtr = GetProcAddress(hModule, "mainFunc");

            if (funcPtr == IntPtr.Zero)
            {
                Debug.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + "函数获取失败" + "\r\n");
                throw new Exception("函数获取失败");
            }

            generatePNG_Function = Marshal.GetDelegateForFunctionPointer<generatePNG>(funcPtr);
        }
        catch (Exception e)
        {
            Debug.WriteLine(DateTime.Now.ToString("HH:mm:ss.fff") + " " + e + "\r\n");
        }
    }
}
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

        public async void showOrHide(bool whetherToShow)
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
        public async Task Log(string message)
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
        private async void settingsButton_Click(object sender, RoutedEventArgs e)
        {
                //读取缓存的用户设置
                StorageFile jsonFile = null;
                if (await ApplicationData.Current.LocalFolder.TryGetItemAsync("settings.json")!=null)
                {
                    jsonFile = await ApplicationData.Current.LocalFolder.GetFileAsync("settings.json");
                    string jsonString = await FileIO.ReadTextAsync(jsonFile);
                    userSettings cachedSettings = null;
                    cachedSettings = JsonSerializer.Deserialize<userSettings>(jsonString);
                    if (cachedSettings != null)
                    {
                        fovSlider.Value = cachedSettings.userFov;
                        switch (cachedSettings.userEnlargement)
                        {
                            case 4:
                                magnificationSelector.SelectedIndex = 0; break;
                            case 8:
                                magnificationSelector.SelectedIndex = 1; break;
                            case 10:
                                magnificationSelector.SelectedIndex = 2; break;
                            default:
                                magnificationSelector.SelectedIndex = 2; break;
                        }
                        switch (cachedSettings.userScreenHeight)
                        {
                            case 2160:
                                resolutionSelector.SelectedIndex = 0; break;
                            case 1440:
                                resolutionSelector.SelectedIndex = 1; break;
                            case 1080:
                                resolutionSelector.SelectedIndex = 2; break;
                            default: resolutionSelector.SelectedIndex = 1; break;
                        }
                ;
                        switch (cachedSettings.userZeroIn)
                        {
                            case 75:
                                zeroingSelector.SelectedIndex = 0; break;
                            case 150:
                                zeroingSelector.SelectedIndex = 1; break;
                            case 300:
                                zeroingSelector.SelectedIndex = 2; break;
                            default: zeroingSelector.SelectedIndex = 0; break;
                        }
                ;
                    }
                }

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
            //在运行目录下创建imgCache
            StorageFolder localFolder = ApplicationData.Current.LocalFolder;
            StorageFile imgCache = await localFolder.CreateFileAsync("imgCache.png", CreationCollisionOption.ReplaceExisting);

            switch (presets.Text)
            {
                case "绿圆点Green Dot":
                    //文件操作放进setCrossHair会闪退不知为何
                    StorageFile greenDot = await StorageFile.GetFileFromApplicationUriAsync(new Uri("ms-appx:///Assets/defaultCrossHair.png"));
                    await greenDot.CopyAndReplaceAsync(imgCache);
                    setCrosshairImg(greenDot);
                    break;
                default:
                    if (initialDllDelegate.generatePNG_Function((ushort)UserScreenResolution.Height, UserFov, UserZeroingDistance, (double)UserMagnification, presets.Text) == 0)
                    {
                        StorageFile crossHairImg = await localFolder.GetFileAsync("OUTPUT.png");
                        await crossHairImg.CopyAndReplaceAsync(imgCache);
                        setCrosshairImg(crossHairImg);
                    }
                    else
                        await Log("生成图片失败");
                    break;
            }
        }

        public async void hideTipSteps(ushort whichToHide)
        {
            try
            {
                if (whichToHide > 0 && whichToHide < 4)
                {
                    
                    await Dispatcher.RunAsync(
                               Windows.UI.Core.CoreDispatcherPriority.Normal,
                               () =>
                               {
                                   StackPanel specificStep = FindName($"step{whichToHide}") as StackPanel;
                                   StackPanel afterSpecificStep;
                                   specificStep.Visibility = Visibility.Collapsed;
                                   if (whichToHide < 3)
                                   {
                                       afterSpecificStep = FindName($"step{whichToHide + 1}") as StackPanel;
                                       afterSpecificStep.Visibility = Visibility.Visible;
                                   }

                               });
                }
                else
                    await Dispatcher.RunAsync(
                               Windows.UI.Core.CoreDispatcherPriority.Normal,
                               () =>
                               {
                                   step1.Visibility = Visibility.Visible;
                                   step2.Visibility = Visibility.Collapsed;
                                   step3.Visibility = Visibility.Collapsed;

                               });
            }
            catch (Exception ex) {Log(ex.ToString());}
        }
        
    }
}
