using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logger.Core.Entities
{
    public readonly record struct ChannelId(int Value)
    {
        public override string ToString() => $"CH{Value}";
    }
}
