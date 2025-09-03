using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logger.Core.Entities
{
    public sealed class Profile
    {
        public string Name { get; init; } = "default";
        public List<ChannelConfig> Channels { get; init; } = new();
        public ErrorDisplayMode ErrorDisplay { get; set; } = ErrorDisplayMode.Live;
        public int SampleRateHz { get; set; } = 5000;     // 5000 یا 100000
    }

    public enum ErrorDisplayMode { Off, Live, Sticky }

}
