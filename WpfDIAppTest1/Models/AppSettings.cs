using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDIAppTest1.Models
{
    public class AppSettings
    {
        /// <summary>
        /// 相机配置字典，Key 为相机ID（如 "Camera1"）
        /// </summary>
        public Dictionary<string, CameraConfig> Cameras { get; set; } = new Dictionary<string, CameraConfig>();
    }
}
