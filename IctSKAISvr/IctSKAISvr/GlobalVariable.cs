using IctSkCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yolov5Net.Scorer;
using Yolov5Net.Scorer.Models;

namespace IctSKAISvr
{
    public class GlobalVariable
    {

        #region [ Singleton ]

        private static GlobalVariable _Instance;
        private static readonly object locker = new object();

        public static GlobalVariable Instance()
        {
            lock (locker)
            {
                if (_Instance == null)
                    _Instance = new GlobalVariable();

                return _Instance;
            }
        }
        #endregion

        #region [ Prop ]

        public string IP { get; set; }
        public int Port { get; set; }
        
        public bool IsSaveImage { get; set; }

        public YoloScorer<YoloCocoP5Model> Scorer { get; set; } = null;

        #endregion

        #region [ Func ]

        public void Init()
        {
            LoadSystemInfo();
            LoadAI();
        }

        public void Deinit()
        {

        }

        public void LoadSystemInfo()
        {
            IP = (AppConfiguration.GetAppConfig("IP") == null ? "" : AppConfiguration.GetAppConfig("IP"));
            Port = int.Parse((AppConfiguration.GetAppConfig("Port") == null ? "" : AppConfiguration.GetAppConfig("Port")));

            IsSaveImage = bool.Parse((AppConfiguration.GetAppConfig("IsSaveImage") == null ? "" : AppConfiguration.GetAppConfig("IsSaveImage")));
        }

        public void LoadAI()
        {
            Scorer = new YoloScorer<YoloCocoP5Model>("weight/yolov5s.onnx");
        }        

        #endregion

        public GlobalVariable()
        {

        }

    }
}
