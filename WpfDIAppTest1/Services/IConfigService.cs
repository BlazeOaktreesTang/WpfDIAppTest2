using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using WpfDIAppTest1.Models;

namespace WpfDIAppTest1.Services
{
    public interface IConfigService
    {
        AppSettings LoadSettings();
        void SaveSettings(AppSettings settings);
        CameraConfig GetCameraConfig(string cameraId);
        void UpdateCameraConfig(string cameraId, CameraConfig config);
    }
}


