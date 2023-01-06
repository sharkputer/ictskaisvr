using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Yolov5Net.Scorer;

namespace IctSKAISvr.Model
{
    public class DetectInfo
    {
        #region [ Prop ]

        public DateTime ReqT { get; set; } = DateTime.Now;
        public Stopwatch DetectingTime { get; set; } = new Stopwatch();


        public string ReqFilepath
        {
            get
            {
                string folderpath = $@"{GlobalVariable.ReqResultFolder}\{ReqT.ToString(@"yyyy\\MM\\dd")}";
                string filepath = $@"{folderpath}\{ReqT.ToString("HH_mm_ss_ffff")}.jpg";

                if (!Directory.Exists(folderpath))
                    Directory.CreateDirectory(folderpath);

                return filepath;
            }
        }

        public string DetectResultFilepath
        {
            get
            {
                string folderpath = $@"{GlobalVariable.ReqResultFolder}\{ReqT.ToString(@"yyyy\\MM\\dd")}";
                string filepath = $@"{folderpath}\{ReqT.ToString("HH_mm_ss_ffff")}_Result.jpg";

                if (!Directory.Exists(folderpath))
                    Directory.CreateDirectory(folderpath);

                return filepath;
            }
        }

        //string DetectFilepath
        //{
        //    get
        //    {
        //        string folderpath = $@"{GlobalVariable.DetectResultFolder}\{ReqT.ToString(@"yyyy\MM\dd")}";
        //        string filepath = $@"{folderpath}\{ReqT.ToString("HH_mm_ss_ffff")}.jpg";

        //        if (!Directory.Exists(folderpath))
        //            Directory.CreateDirectory(folderpath);

        //        return filepath;
        //    }
        //}

        //Image ReqImage = null;

        List<Areainfo> AreaInfos = new List<Areainfo>();
        List<Areainfo> ResultAreaInfos = new List<Areainfo>();

        #endregion

        #region [ Serialize & Deserialize ]

        public JObject SerializeResponse()
        {
            JObject json = new JObject();

            json["car_count"] = ResultAreaInfos.Count.ToString();

            JArray Areas = new JArray();

            foreach (Areainfo area in ResultAreaInfos)
            {
                JObject areajson = new JObject();

                areajson["enf_area_id"] = $"{area.ID}";
                areajson["xy1"] = "{" + $"{area.XY1.X}, {area.XY1.Y}" + "}";
                areajson["xy2"] = "{" + $"{area.XY2.X}, {area.XY2.Y}" + "}";
                areajson["xy3"] = "{" + $"{area.XY3.X}, {area.XY3.Y}" + "}";
                areajson["xy4"] = "{" + $"{area.XY4.X}, {area.XY4.Y}" + "}";
                areajson["class_name"] = $"{area.Label}";

                Areas.Add(areajson);
            }

            json["car_area"] = Areas;

            return json;
        }

        public void Deserialize(JObject json)
        {
            ReqT = DateTime.Now;

            // 이미지 저장
            byte[] img_data = Convert.FromBase64String(json["enf_image"].ToString());
            File.WriteAllBytes(ReqFilepath, img_data);

            //using (var ms = new MemoryStream(img_data))
            //{
            //    ReqImage = Image.FromStream(ms);
            //}

            // 영역 가져오기
            JArray AreaArray = JArray.Parse(json["enf_area"].ToString());

            foreach (JObject areajson in AreaArray)
            {
                Areainfo areainfo = new Areainfo();

                areainfo.ID = areajson["enf_area_id"].ToString();

                string[] xy1_str = areajson["xy1"].ToString().Replace("{", "").Replace("}", "").Split(',');
                areainfo.XY1 = new Point(int.Parse(xy1_str[0]), int.Parse(xy1_str[1]));

                string[] xy2_str = areajson["xy2"].ToString().Replace("{", "").Replace("}", "").Split(',');
                areainfo.XY2 = new Point(int.Parse(xy2_str[0]), int.Parse(xy2_str[1]));

                string[] xy3_str = areajson["xy4"].ToString().Replace("{", "").Replace("}", "").Split(',');
                areainfo.XY3 = new Point(int.Parse(xy3_str[0]), int.Parse(xy3_str[1]));

                string[] xy4_str = areajson["xy3"].ToString().Replace("{", "").Replace("}", "").Split(',');
                areainfo.XY4 = new Point(int.Parse(xy4_str[0]), int.Parse(xy4_str[1]));

                AreaInfos.Add(areainfo);
            }

        }

        public void DetectBottomCar()
        {
            if (!File.Exists(ReqFilepath))
                return;
            DetectingTime.Start();
            List<PredictionInfo> predictions = AiInfo.Detect(ReqFilepath);
            DetectingTime.Stop();
            List<PredictionInfo> PredCars = predictions.FindAll(x => x.Label == "car" || x.Label == "motorbike" || x.Label == "bus" || x.Label == "truck" || x.Label == "cell phone");


            foreach (Areainfo area in AreaInfos)
            {
                List<double> pxs = new List<double>();
                List<double> pys = new List<double>();

                pxs.Add(area.XY1.X);
                pxs.Add(area.XY2.X);
                pxs.Add(area.XY3.X);
                pxs.Add(area.XY4.X);

                pys.Add(area.XY1.Y);
                pys.Add(area.XY2.Y);
                pys.Add(area.XY3.Y);
                pys.Add(area.XY4.Y);

                List<PredictionInfo> InnerAreas = new List<PredictionInfo>();

                foreach (PredictionInfo pred in PredCars)
                {
                    PointF PointBtm = new PointF(pred.Rectangle.X + (pred.Rectangle.Width / 2), pred.Rectangle.Y + pred.Rectangle.Height);

                    int Result = PointInPolygon(PointBtm.X, PointBtm.Y, pxs, pys);

                    if (Result != -1)
                    {
                        // 해당 영역 내부에 있다고 판단
                        InnerAreas.Add(pred);
                    }
                }

                float btmpoint = 0;
                PredictionInfo BottomInnerArea = null;

                foreach (PredictionInfo innerarea in InnerAreas)
                {
                    if (btmpoint <= (innerarea.Rectangle.Y + innerarea.Rectangle.Height))
                    {
                        BottomInnerArea = innerarea;
                    }
                }

                if (BottomInnerArea != null)
                {
                    Areainfo ResultAreaInfo = new Areainfo();
                    ResultAreaInfo.ID = area.ID;

                    ResultAreaInfo.XY1 = new Point(BottomInnerArea.Rectangle.X.ToInt(), BottomInnerArea.Rectangle.Y.ToInt());
                    ResultAreaInfo.XY2 = new Point(BottomInnerArea.Rectangle.X.ToInt() + BottomInnerArea.Rectangle.Width.ToInt(), BottomInnerArea.Rectangle.Y.ToInt());
                    ResultAreaInfo.XY3 = new Point(BottomInnerArea.Rectangle.X.ToInt(), BottomInnerArea.Rectangle.Y.ToInt() + BottomInnerArea.Rectangle.Height.ToInt());
                    ResultAreaInfo.XY4 = new Point(BottomInnerArea.Rectangle.X.ToInt() + BottomInnerArea.Rectangle.Width.ToInt(), BottomInnerArea.Rectangle.Y.ToInt() + BottomInnerArea.Rectangle.Height.ToInt());

                    ResultAreaInfo.Label = BottomInnerArea.Label;

                    ResultAreaInfos.Add(ResultAreaInfo);
                }
            }
        }

        public async Task SaveDrawImage()
        {
            using (Image img = Image.FromFile(ReqFilepath)) 
            using (Graphics ImgGrap = Graphics.FromImage(img)) 
            {
                foreach (Areainfo area in AreaInfos)
                {
                    ImgGrap.DrawPolygon(new Pen(Color.Red, 4), new PointF[4] { area.XY1, area.XY2, area.XY3, area.XY4 });
                }

                foreach (Areainfo area in ResultAreaInfos)
                {
                    ImgGrap.DrawPolygon(new Pen(Color.Green, 4), new PointF[4] { area.XY1, area.XY2, area.XY4, area.XY3 });

                    var (x, y) = (area.XY1.X - 6, area.XY1.Y - 50);
                    ImgGrap.DrawString($"{area.Label}",
                    new Font("Arial", 50, GraphicsUnit.Pixel), Brushes.Orange,
                    new PointF(x, y));
                }

                img.Save(DetectResultFilepath);
                img.Dispose();
            }            
        }

        /// <summary>
		/// Determine if a point is in a polygon.
		/// </summary>
		/// <param name="x">point x</param>
		/// <param name="y">point y</param>
		/// <param name="px">polygon x</param>
		/// <param name="py">polygon y</param>
		/// <returns>
		/// 1: point inside polygon
		/// 0: point on polygon
		/// -1: point outside polygon
		/// </returns>
		static int PointInPolygon(double x, double y, IEnumerable<double> px, IEnumerable<double> py)
        {
            var p = px.Zip(py, (x_, y_) => new { x = x_, y = y_ });
            return p.Zip(p.Skip(1).Concat(p), (a, b) =>
            {
                if (a.y == y && b.y == y)
                    return (a.x <= x && x <= b.x) || (b.x <= x && x <= a.x) ? 0 : 1;
                return a.y <= b.y ?
                    y <= a.y || b.y < y ? 1 : Math.Sign((a.x - x) * (b.y - y) - (a.y - y) * (b.x - x)) :
                    y <= b.y || a.y < y ? 1 : Math.Sign((b.x - x) * (a.y - y) - (b.y - y) * (a.x - x));
            }).Aggregate(-1, (r, v) => r * v);
        }

        #endregion

        public DetectInfo()
        {

        }
    }
}
