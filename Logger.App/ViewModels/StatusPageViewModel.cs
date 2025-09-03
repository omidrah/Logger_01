using Avalonia.Media;
using Logger.App.Services;
using Logger.Core.Entities;
using Logger.Logging;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace Logger.App.ViewModels
{
    public sealed class TileVM : ReactiveObject
    {
        public ChannelId Id { get; }
        public string Title => $"کانال {Id.Value}";
        private bool _hidden;
        public bool Hidden { get => _hidden; set => this.RaiseAndSetIfChanged(ref _hidden, value); }

        private IBrush _bg = Brushes.Transparent; // خالی = مخفی
        public IBrush Background { get => _bg; set => this.RaiseAndSetIfChanged(ref _bg, value); }

        // حالت ایستا:
        private bool _latchedError;

        public TileVM(ChannelId id) { Id = id; }

        public void Update(double value, Thresholds t, ErrorDisplayMode mode)
        {
            var isErr = ThresholdPolicy.IsError(value, t);
            if (mode is ErrorDisplayMode.Off)
            {
                Background = Brushes.LightGray; return;
            }
            if (mode is ErrorDisplayMode.Sticky)
            {
                if (isErr) _latchedError = true;
                Background = _latchedError ? Brushes.Red : Brushes.LightGreen;
            }
            else
            {
                Background = isErr ? Brushes.Red : Brushes.LightGreen;
            }
        }

        public void ResetSticky() => _latchedError = false;
    }

    public sealed class StatusPageViewModel : ReactiveObject
    {
        public ObservableCollection<TileVM> Tiles { get; } = new();
        private readonly ReadOnlyDictionary<ChannelId, Thresholds> _thresholds;
        private readonly ObservableAsPropertyHelper<bool> _canStop;
        public bool CanStop => _canStop.Value;

        public ReactiveCommand<Unit, Unit> StartCmd { get; }
        public ReactiveCommand<Unit, Unit> StopCmd { get; }
        public ReactiveCommand<Unit, Unit> NewFileCmd { get; }

        public ReactiveCommand<Unit, Unit> SetErrorModeOff { get; }
        public ReactiveCommand<Unit, Unit> SetErrorModeLive { get; }
        public ReactiveCommand<Unit, Unit> SetErrorModeSticky { get; }

        private ErrorDisplayMode _mode = ErrorDisplayMode.Live;

        public StatusPageViewModel(Profile profile, SampleBus bus, ExcelWriterManager writerMgr)
        {
            // ایجاد 32 بلوک
            for (int i = 1; i <= 32; i++) Tiles.Add(new TileVM(new ChannelId(i)));

            // فعال/غیرفعال بر اساس تنظیمات:
            foreach (var ch in Tiles)
            {
                var cfg = profile.Channels.FirstOrDefault(c => c.Id.Equals(ch.Id));
                ch.Hidden = cfg is null || !cfg.Enabled;
                ch.Background = ch.Hidden ? Brushes.Transparent : Brushes.LightGray;
            }

            // ساخت آستانه‌ها
            _thresholds = profile.Channels
                .Where(c => c.Enabled)
                .ToDictionary(
                    c => c.Id,
                    c => ThresholdPolicy.Build(c.SelectedVoltage, c.LowerPct, c.UpperPct).abs
                )
                .AsReadOnly();

            // دریافت نمونه‌ها و به‌روزکردن UI با throttle
            bus.Channel.Reader
               .ReadAllAsync()
               .Buffer(TimeSpan.FromMilliseconds(100)) // نرخ‌محدود UI
               .Where(batch => batch.Count > 0)
               .ObserveOn(RxApp.MainThreadScheduler)
               .Subscribe(batch =>
               {
                   foreach (var s in batch)
                   {
                       if (_thresholds.TryGetValue(s.Channel, out var th))
                           Tiles[s.Channel.Value - 1].Update(s.Voltage, th, _mode);
                   }
               });

            StartCmd = ReactiveCommand.Create(writerMgr.Start);
            StopCmd = ReactiveCommand.Create(writerMgr.Stop, writerMgr.CanStopObservable);
            NewFileCmd = ReactiveCommand.Create(writerMgr.NewFile);

            SetErrorModeOff = ReactiveCommand.Create(() => { _mode = ErrorDisplayMode.Off; });
            SetErrorModeLive = ReactiveCommand.Create(() => { _mode = ErrorDisplayMode.Live; });
            SetErrorModeSticky = ReactiveCommand.Create(() => { _mode = ErrorDisplayMode.Sticky; foreach (var t in Tiles) t.ResetSticky(); });

            _canStop = writerMgr.CanStopObservable.ToProperty(this, x => x.CanStop);
        }
    }
}
