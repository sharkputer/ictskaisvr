using IctSKAISvr.Model;
using IctSkCommon;
using IctSkCommon.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Telerik.Windows.Controls;
using WatsonWebserver;

namespace IctSKAISvr
{
    /// <summary>
    /// MainWindow.xaml에 대한 상호 작용 논리
    /// </summary>
    public partial class MainWindow : RadWindow
    {
        public MainWindowViewModel VM = null;

        public MainWindow()
        {
            InitializeComponent();

            VM = new MainWindowViewModel();
            this.DataContext = VM;

            DispatcherTimer TimeT = new DispatcherTimer();
            TimeT.Interval = TimeSpan.FromSeconds(1);
            TimeT.Tick += TimeT_Tick;
            TimeT.Start();

            DispatcherTimer DeleteResultT = new DispatcherTimer();
            DeleteResultT.Interval = TimeSpan.FromHours(1);
            DeleteResultT.Tick += DeleteResultT_Tick;
            DeleteResultT.Start();
        }

        private void DeleteResultT_Tick(object sender, EventArgs e)
        {
            DateTime NowT = DateTime.Now.AddDays(-1 * GlobalVariable.Instance().SaveDays);

            string folderpath = GlobalVariable.ReqResultFolder;

            foreach (DirectoryInfo di_y in new DirectoryInfo(folderpath).GetDirectories())
            {
                int year = int.Parse(di_y.Name);

                if (NowT.Year > year)
                {
                    di_y.Delete(true);
                }
                else
                {
                    foreach (DirectoryInfo di_m in new DirectoryInfo(di_y.FullName).GetDirectories())
                    {
                        int month = int.Parse(di_m.Name);

                        if (NowT.Month > month)
                        {
                            di_m.Delete(true);
                        }
                        else
                        {
                            foreach (DirectoryInfo di_d in new DirectoryInfo(di_m.FullName).GetDirectories())
                            {
                                int day = int.Parse(di_d.Name);

                                if (NowT.Day > day)
                                {
                                    di_d.Delete(true);
                                }
                            }
                        }
                    }
                }
            }
        }

        private void TimeT_Tick(object sender, EventArgs e)
        {
            TimeBlock.Text = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}";
        }

        private void RadWindow_Closed(object sender, WindowClosedEventArgs e)
        {
            VM.DestroyServer();
            GlobalVariable.Instance().Deinit();
            Environment.Exit(0);
        }
    }

    public class MainWindowViewModel : Notifier
    {

        #region [ Prop ]

        public const int MaxDetectInfos = 2048;
        public ObservableCollection<DetectInfo> DetectInfos { get; set; } = new ObservableCollection<DetectInfo>();

        #endregion

        #region [ Evt ]

        private RelayCommand _ClearCmd = null;
        public RelayCommand ClearCmd
        {
            get { return _ClearCmd ?? (_ClearCmd = new RelayCommand(OnClear)); }
        }

        private void OnClear()
        {
            DetectInfos.Clear();
        }

        #endregion

        #region [ WebSvr ]

        Server WebSvr = null;

        public void CreateServer()
        {
            WebSvr = new Server(GlobalVariable.Instance().IP, GlobalVariable.Instance().Port, false, HomeIndex);
            WebSvr.Routes.Dynamic.Add(HttpMethod.POST, new Regex(@"^/car(.*)$"), ReqDetectCar);

            WebSvr.Start();
        }

        public void DestroyServer()
        {
            if (WebSvr != null)
            {
                if (WebSvr.IsListening)
                    WebSvr.Stop();

                WebSvr.Dispose();
                WebSvr = null;
            }
        }

        #region [ Request ]

        async Task HomeIndex(HttpContext ctx)
        {
            LogFile.WriteLog($"Request to {ctx.Request.Url} Default", $"Request");
            ctx.Response.StatusCode = 200;
            ctx.Response.StatusDescription = "OK";

            string Name = System.Diagnostics.Process.GetCurrentProcess().ProcessName;
            await ctx.Response.Send($"(Default URL) {Name} is running !!!!");
        }

        async Task ReqDetectCar(HttpContext ctx)
        {
            string request = ctx.Request.DataAsString;
            string response = "";

            try
            {
                JObject obj = JObject.Parse(request);

                if (obj != null)
                {
                    DetectInfo detectinfo = new DetectInfo();

                    detectinfo.Deserialize(obj);

                    detectinfo.DetectBottomCar();

                    detectinfo.SaveDrawImage();

                    response = detectinfo.SerializeResponse().ToString();

                    AddDetectInfo(detectinfo);
                }
            }
            catch (Exception ex)
            {
                JObject json = new JObject();
                json["result_code"] = "99";
                json["result_desc"] = "failed";

                response = json.ToString();

                LogFile.WriteLog($"SignalChangeHandler\n(Error)\n{ex.Message}\n(StackTrace)\n{ex.StackTrace}\n(Request)\n{request}");
                return;
            }
            finally
            {
                ctx.Response.StatusCode = 200;
                ctx.Response.StatusDescription = "OK";
                await ctx.Response.Send(response);
            }
        }

        #endregion

        #endregion

        #region [ Func ]

        private void AddDetectInfo(DetectInfo detect)
        {
            if (DetectInfos.Count > MaxDetectInfos)
            {
                DetectInfos.RemoveAt(0);
            }

            DetectInfos.Add(detect);
        }

        #endregion

        public MainWindowViewModel()
        {
            CreateServer();
        }

    }
}
