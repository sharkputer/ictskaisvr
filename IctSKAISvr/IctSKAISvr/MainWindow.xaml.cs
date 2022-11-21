using IctSKAISvr.Model;
using IctSkCommon;
using IctSkCommon.Utils;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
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

                    if (GlobalVariable.Instance().IsSaveImage)
                        detectinfo.SaveDrawImage();

                    response = detectinfo.SerializeResponse().ToString();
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

        public MainWindowViewModel()
        {
            CreateServer();
        }

    }
}
