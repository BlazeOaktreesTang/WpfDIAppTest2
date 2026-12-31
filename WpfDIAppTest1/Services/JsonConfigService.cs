using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WpfDIAppTest1.Models;

namespace WpfDIAppTest1.Services
{
    public class JsonConfigService : IConfigService
    {
        private readonly string _configFilePath;
        private AppSettings _cachedSettings;
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true, // 格式化输出，方便手动编辑
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        };

        public JsonConfigService(string configFileName = "appsettings.json")
        {
            // 配置文件放在程序运行目录下
            _configFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, configFileName);
            _cachedSettings = LoadSettings();
        }

        public AppSettings LoadSettings()
        {
            try
            {
                if (File.Exists(_configFilePath))
                {
                    string json = File.ReadAllText(_configFilePath);
                    var settings = JsonSerializer.Deserialize<AppSettings>(json, _jsonOptions);
                    return settings ?? new AppSettings();
                }
                else
                {
                    // 文件不存在，创建默认配置
                    var defaultSettings = new AppSettings();
                    SaveSettings(defaultSettings);
                    return defaultSettings;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"配置文件读取失败，使用默认值: {ex.Message}");
                return new AppSettings();
            }
        }

        public void SaveSettings(AppSettings settings)
        {
            try
            {
                string json = JsonSerializer.Serialize(settings, _jsonOptions);
                File.WriteAllText(_configFilePath, json);
                _cachedSettings = settings;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"配置文件保存失败: {ex.Message}");
            }
        }

        public CameraConfig GetCameraConfig(string cameraId)
        {
            if (_cachedSettings.Cameras.ContainsKey(cameraId))
            {
                return _cachedSettings.Cameras[cameraId];
            }
            // 返回默认配置
            return new CameraConfig();
        }

        public void UpdateCameraConfig(string cameraId, CameraConfig config)
        {
            if (_cachedSettings.Cameras.ContainsKey(cameraId))
            {
                _cachedSettings.Cameras[cameraId] = config;
            }
            else
            {
                _cachedSettings.Cameras.Add(cameraId, config);
            }
            SaveSettings(_cachedSettings);
        }
    }
}
