using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logger.Core.Entities
{
    public sealed class ChannelConfig
    {
        public ChannelId Id { get; init; }
        public bool Enabled { get; set; }
        public string? LocationLabel { get; set; }        // "موقعیت #123"
        public double SelectedVoltage { get; set; }       // ولتاژ سلکتور (ولت)
        public double LowerPct { get; set; }              // % پایین مجاز
        public double UpperPct { get; set; }              // % بالای مجاز
    }
}
