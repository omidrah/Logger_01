using Logger.Core.Entities;
using System.Net.Sockets;
using System.Threading.Channels;

namespace Logger.Device
{
    public sealed class UdpReceiver : IAsyncDisposable
    {
        private readonly UdpClient _udp;
        private readonly Channel<Sample> _out; // به pipeline
        private readonly CancellationTokenSource _cts = new();

        public UdpReceiver(int port, Channel<Sample> output)
        {
            _udp = new UdpClient(port);
            _out = output;
        }

        public Task StartAsync() => Task.Run(async () =>
        {
            while (!_cts.IsCancellationRequested)
            {
                var res = await _udp.ReceiveAsync(_cts.Token);
                ParsePacket(res.Buffer, DateTime.UtcNow);
            }
        });

        private void ParsePacket(ReadOnlySpan<byte> span, DateTime hostUtc)
        {
            // TODO: parse header/seq/ticks/loop samples ...
            // به ازای هر کانال:
            // var sample = new Sample(new ChannelId(ch), deviceTicks, hostUtc, volts);
            // _out.Writer.TryWrite(sample); // بدون await تا تلفات نداشته باشیم
        }

        public async ValueTask DisposeAsync()
        {
            _cts.Cancel();
            _udp.Dispose();
            _cts.Dispose();
            // Channel را نمی‌بندیم؛ لایه بالاتر مدیریت کند
            await Task.CompletedTask;
        }
    }
}
