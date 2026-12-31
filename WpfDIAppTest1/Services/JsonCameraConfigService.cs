using System.IO;
using System.Text.Json;
using WpfDIAppTest1.Models;

public interface ICameraConfigService
{
    CameraConfig LoadConfig(string cameraId);
    void SaveConfig(string cameraId, CameraConfig config);
}

public class JsonCameraConfigService : ICameraConfigService
{
    private readonly string _configDirectory;

    public JsonCameraConfigService(string configDirectory = "Configs")
    {
        _configDirectory = configDirectory;
        if (!Directory.Exists(_configDirectory))
        {
            Directory.CreateDirectory(_configDirectory);
        }
    }

    public CameraConfig LoadConfig(string cameraId)
    {
        string filePath = Path.Combine(_configDirectory, $"camera_{cameraId}.json");

        if (File.Exists(filePath))
        {
            string json = File.ReadAllText(filePath);
            // 使用 System.Text.Json 反序列化
            return JsonSerializer.Deserialize<CameraConfig>(json);
        }

        // 如果文件不存在，返回默认配置
        return new CameraConfig();
    }

    public void SaveConfig(string cameraId, CameraConfig config)
    {
        string filePath = Path.Combine(_configDirectory, $"camera_{cameraId}.json");
        // 格式化输出，方便查看
        string json = JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(filePath, json);
    }
}