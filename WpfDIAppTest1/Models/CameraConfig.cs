using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDIAppTest1.Models
{
    public class CameraConfig
    {
        public int CameraIndex { get; set; } = 0;
        public double Exposure { get; set; } = 0;
        public double Contrast { get; set; } = 64;
        public double Brightness { get; set; } = 128;
        public double Saturation { get; set; } = 64;
        public double Sharpness { get; set; } = 0;
        public double Gamma { get; set; } = 1.0;

        // 阈值相关（你之前提到的）
        public string ThreshRect { get; set; } = "0,0,0,0";
        public string ThreshMin { get; set; } = "0";
        public string ExpressLimitMax { get; set; } = "0";
    }
}
