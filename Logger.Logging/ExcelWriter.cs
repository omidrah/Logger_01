using Logger.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logger.Logging
{
    public sealed class ExcelWriter : IAsyncDisposable
    {
        private readonly XLWorkbook _wb = new();
        private readonly IXLWorksheet _ws;
        private readonly List<Sample> _batch = new(50_000);
        private readonly string _path;
        private int _row = 1;
        private readonly CancellationTokenSource _cts = new();

        public ExcelWriter(string basePath, string fileNameStem /* کاربر */, int sampleRate, Profile profile)
        {
            Directory.CreateDirectory(basePath);
            var stamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            _path = Path.Combine(basePath, $"{fileNameStem}_{stamp}.xlsx");
            _ws = _wb.AddWorksheet("Log");
            _ws.Cell(_row, 1).Value = "HostTime";
            _ws.Cell(_row, 2).Value = "DeviceTicks";
            _ws.Cell(_row, 3).Value = "Channel";
            _ws.Cell(_row, 4).Value = "Voltage";
            _row++;
        }

        public void Add(Sample s)
        {
            _batch.Add(s);
            if (_batch.Count >= 10_000) FlushBatch();
        }

        public void FlushBatch()
        {
            foreach (var s in _batch)
            {
                _ws.Cell(_row, 1).Value = s.HostUtc;
                _ws.Cell(_row, 2).Value = s.DeviceTicks;
                _ws.Cell(_row, 3).Value = s.Channel.Value;
                _ws.Cell(_row, 4).Value = s.Voltage;
                _row++;
            }
            _batch.Clear();
        }

        public async ValueTask DisposeAsync()
        {
            FlushBatch();
            _wb.SaveAs(_path);
            await Task.CompletedTask;
        }

        public string Path => _path;
    }

}
