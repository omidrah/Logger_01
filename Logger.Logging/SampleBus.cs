using Logger.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace Logger.Logging
{
    public sealed class SampleBus
    {
        public Channel<Sample> Channel { get; } =
            System.Threading.Channels.Channel.CreateBounded<Sample>(new BoundedChannelOptions(500_000)
            {
                FullMode = BoundedChannelFullMode.DropOldest // با اولویت حفظ جدیدها
            });
    }

}
