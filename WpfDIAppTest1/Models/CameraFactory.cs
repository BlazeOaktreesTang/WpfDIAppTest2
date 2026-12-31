using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfDIAppTest1.Services;

namespace WpfDIAppTest1.Models
{
    public interface ICameraFactory
    {
        ICameraService CreateCamera(string cameraId);
    }

    public class CameraFactory : ICameraFactory
    {
        public ICameraService CreateCamera(string cameraId)
        {
            // 根据 ID 返回不同的相机实例（或者从硬件列表中查找）
            return new CameraService(cameraId);
        }
    }
}
