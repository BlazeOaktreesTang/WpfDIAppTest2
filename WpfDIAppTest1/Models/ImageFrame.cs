using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDIAppTest1.Models
{
    public record ImageFrame
    {
        //public byte[] Data { get; init; } = Array.Empty<byte>();
        //public int Width { get; init; }
        //public int Height { get; init; }
        //public long TimestampUs { get; init; }
        //public string CameraId { get; init; } = string.Empty;
        public Mat Frame { get; set; }
        public long Timestamp { get; set; }
    }
}
