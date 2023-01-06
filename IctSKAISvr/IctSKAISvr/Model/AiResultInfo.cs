using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yolov5Net.Scorer;

namespace IctSKAISvr.Model
{
    public class PredictionInfo
    {
        public string Label { get; set; }
        public RectangleF Rectangle { get; set; }
        public float Score { get; set; }
    }

    public class AiInfo
    {
        public static List<PredictionInfo> Detect(string filepath)
        {
            if (GlobalVariable.Instance().IsUseGPU)
                return DetectGPU(filepath);
            else
                return DetectCPU(filepath);
        }

        private static List<PredictionInfo> DetectCPU(string filepath)
        {
            using (Image img = Image.FromFile(filepath))
            {
                List<YoloPrediction> predictions = GlobalVariable.Instance().Detector_CPU.Predict(img);

                List<PredictionInfo> Results = new List<PredictionInfo>();
                foreach (var prediction in predictions)
                {
                    PredictionInfo predict = new PredictionInfo();
                    predict.Label = prediction.Label.Name;
                    predict.Rectangle = prediction.Rectangle;
                    predict.Score = prediction.Score;

                    Results.Add(predict);
                }

                return Results;
            }              
        }

        private static List<PredictionInfo> DetectGPU(string filepath)
        {
            //List<YoloItem> predictions = GlobalVariable.Instance().Detector_GPU.Detect(filepath).ToList();

            //List<PredictionInfo> Results = new List<PredictionInfo>();
            //foreach (var prediction in predictions)
            //{
            //    PredictionInfo predict = new PredictionInfo();
            //    predict.Label = prediction.Type;
            //    predict.Rectangle = new RectangleF(prediction.X, prediction.Y, prediction.Width, prediction.Height);
            //    predict.Score = float.Parse(prediction.Confidence.ToString());

            //    Results.Add(predict);
            //}

            //return Results;

            return null;
        }
    }
}
