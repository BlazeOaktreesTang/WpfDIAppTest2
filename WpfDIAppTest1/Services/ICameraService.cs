using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfDIAppTest1.Models;

namespace WpfDIAppTest1.Services
{
    public interface ICameraService : IDisposable
    {
        /// <summary>
        /// 相机连接状态
        /// </summary>
        bool IsConnected { get; }
        /// <summary>
        /// 图像采集事件（在 SDK 内部线程触发，需注意跨线程更新 UI）
        /// </summary>
        event Action<ImageFrame>? OnFrameReceived;
        /// <summary>
        /// 连接状态变更事件
        /// </summary>
        event Action<bool>? ConnectionStateChanged;
        /// <summary>
        /// 初始化并连接相机
        /// </summary>
        /// <param name="serialNumberOrIp">相机序列号或 IP 地址</param>
        Task<bool> ConnectAsync(string serialNumberOrIp);
        /// <summary>
        /// 断开连接并释放资源
        /// </summary>
        void Disconnect();
        /// <summary>
        /// 启动图像采集
        /// </summary>
        Task StartAcquisitionAsync();
        /// <summary>
        /// 停止图像采集
        /// </summary>
        Task StopAcquisitionAsync();
        /// <summary>
        /// 软触发拍照（仅在触发模式下有效）
        /// </summary>
        void SoftwareTrigger();
        /// <summary>
        /// 设置通用参数（如曝光、增益、对比度等）
        /// 使用泛型或 object 以兼容不同 SDK 的参数类型
        /// </summary>
        /// <param name="paramName">参数名称（如 "ExposureTime", "Gain"）</param>
        /// <param name="value">参数值</param>
        bool SetParameter(string paramName, object value);
        /// <summary>
        /// 获取当前参数值
        /// </summary>
        object? GetParameter(string paramName);
        /// <summary>
        /// 设置触发模式
        /// </summary>
        bool SetTriggerMode(CameraTriggerMode mode);
        Task ApplyAllParametersAsync();
    }
}
