using IctSkCommon;
using System;
using System.Collections.Generic;
using System.IO;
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
        
        public int SaveDays { get; set; }

        //CPU 버전 고정, GPU 라이브러리 구동 오류 원인 못 찾음
        public bool IsUseGPU { get; set; } = false;

        //CPU
        public YoloScorer<YoloCocoP5Model> Detector_CPU { get; set; } = null;
        //GPU
        //public YoloWrapper Detector_GPU { get; set; } = null;

        public const string ReqResultFolder = "DetectResult";
        //public const string DetectResultFolder = "DetectResult";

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
            IP = (AppConfiguration.GetAppConfig("IP") == null ? "127.0.0.1" : AppConfiguration.GetAppConfig("IP"));
            Port = int.Parse((AppConfiguration.GetAppConfig("Port") == null ? "9000" : AppConfiguration.GetAppConfig("Port")));

            SaveDays = int.Parse((AppConfiguration.GetAppConfig("SaveDays") == null ? "1" : AppConfiguration.GetAppConfig("SaveDays")));

            //IsUseGPU = bool.Parse(AppConfiguration.GetAppConfig("IsUseGPU") == null ? "false" : AppConfiguration.GetAppConfig("IsUseGPU"));
        }

        public void LoadAI()
        {
            if (IsUseGPU)
            {
                //string cfg_path = "cfg/yolov3.cfg";
                //string coconames_path = "cfg/coco.names";
                //string weight_path = "weight/yolov3.weight";
                //Detector_GPU = new YoloWrapper(cfg_path, weight_path, coconames_path);
            }
            else
            {
                Detector_CPU = new YoloScorer<YoloCocoP5Model>("weight/yolov5s.onnx");
            }            
        }        

        #endregion

        public GlobalVariable()
        {

        }

    }
}
