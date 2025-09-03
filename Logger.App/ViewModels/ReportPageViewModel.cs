using ClosedXML.Excel;
using DynamicData;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using Logger.Core.Entities;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logger.App.ViewModels
{
    public sealed class ReportPageViewModel : ReactiveObject
    {
        public ObservableCollection<string> AvailableFiles { get; } = new();
        public ObservableCollection<int> Channels { get; } = new(Enumerable.Range(1, 32));
        public ISeries[] Series { get; private set; } = Array.Empty<ISeries>();
        public ObservableCollection<ErrorSpan> ErrorSpans { get; } = new();

        public async Task LoadAsync(string file, int channel, Thresholds th)
        {
            // فایل اکسل را بخوان (یا CSV سریع‌تر است). اینجا برای ساده‌سازی با ClosedXML:
            using var wb = new XLWorkbook(file);
            var ws = wb.Worksheet(1);
            var rows = ws.RangeUsed().RowsUsed().Skip(1);

            var pointsOk = new List<(double X, double Y)>();
            var pointsError = new List<(double X, double Y)>();

            DateTime? t0 = null;
            DateTime? prev = null;
            ErrorSpan? currentSpan = null;

            foreach (var r in rows)
            {
                var host = r.Cell(1).GetDateTime();
                var ch = r.Cell(3).GetValue<int>();
                var val = r.Cell(4).GetDouble();
                if (ch != channel) continue;

                t0 ??= host;
                double x = (host - t0.Value).TotalSeconds;

                bool err = ThresholdPolicy.IsError(val, th);
                if (err)
                {
                    pointsError.Add((x, val));
                    if (currentSpan is null) currentSpan = new ErrorSpan { Start = host, Min = val, Max = val };
                    else { currentSpan.Min = Math.Min(currentSpan.Min, val); currentSpan.Max = Math.Max(currentSpan.Max, val); }
                }
                else
                {
                    pointsOk.Add((x, val));
                    if (currentSpan is not null) { currentSpan.End = prev; ErrorSpans.Add(currentSpan); currentSpan = null; }
                }
                prev = host;
            }
            if (currentSpan is not null) { currentSpan.End = prev; ErrorSpans.Add(currentSpan); }

            Series = new ISeries[] {
          new ScatterSeries<double> { Values = pointsOk.Select(p => new SkiaSharpDrawing.SKPoint((float)p.X,(float)p.Y)) },
          new ScatterSeries<double> { Values = pointsError.Select(p => new SkiaSharpDrawing.SKPoint((float)p.X,(float)p.Y)) }
        };
            this.RaisePropertyChanged(nameof(Series));
        }
    }

    public sealed class ErrorSpan
    {
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public double Min { get; set; }
        public double Max { get; set; }
        public TimeSpan Duration => (End ?? Start ?? DateTime.MinValue) - (Start ?? DateTime.MinValue);
    }
}
