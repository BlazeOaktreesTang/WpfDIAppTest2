using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfDIAppTest1.Services;

namespace WpfDIAppTest1.Models
{
    public class CameraService : ICameraService
    {
        private string _cameraId;

        // 构造函数接收 cameraId
        public CameraService(string cameraId)
        {
            _cameraId = cameraId;
        }

        public bool IsConnected => throw new NotImplementedException();

        public event Action<ImageFrame>? OnFrameReceived;
        public event Action<bool>? ConnectionStateChanged;

        public Task ApplyAllParametersAsync()
        {
            throw new NotImplementedException();
        }

        public Task<bool> ConnectAsync(string serialNumberOrIp)
        {
            throw new NotImplementedException();
        }

        public void Disconnect()
        {
            throw new NotImplementedException();
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public object? GetParameter(string paramName)
        {
            throw new NotImplementedException();
        }

        public bool SetParameter(string paramName, object value)
        {
            throw new NotImplementedException();
        }

        public bool SetTriggerMode(CameraTriggerMode mode)
        {
            throw new NotImplementedException();
        }

        public void SoftwareTrigger()
        {
            throw new NotImplementedException();
        }

        public Task StartAcquisitionAsync()
        {
            throw new NotImplementedException();
        }

        public Task StopAcquisitionAsync()
        {
            throw new NotImplementedException();
        }

        
    }
}
