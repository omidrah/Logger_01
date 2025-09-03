using Logger.Core.Entities;
using Logger.Logging;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Disposables;
using System.Reactive.Subjects;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace Logger.App.Services
{
    public sealed class ExcelWriterManager : ReactiveObject, IDisposable
    {
        private ExcelWriter? _writer;
        private readonly SampleBus _bus;
        private readonly CompositeDisposable _disp = new();

        private readonly BehaviorSubject<bool> _canStop = new(false);
        public IObservable<bool> CanStopObservable => _canStop;
        public ReactiveCommand<Unit, Unit> WhenCanStop => ReactiveCommand.Create(() => { }, _canStop);

        private readonly string _folder;
        private readonly string _stem;
        public ExcelWriterManager(SampleBus bus, string folder, string nameStem)
        {
            _bus = bus; _folder = folder; _stem = nameStem;
        }

        public void Start()
        {
            if (_writer != null) return;
            _writer = new ExcelWriter(_folder, _stem, /*rate*/ 0, /*profile*/ new Profile());
            _bus.Channel.Reader.ReadAllAsync().Subscribe(s => _writer.Add(s)).DisposeWith(_disp);
            _canStop.OnNext(true);
        }

        public void Stop()
        {
            if (_writer == null) return;
            _disp.Clear();
            _writer.DisposeAsync().GetAwaiter().GetResult();
            _writer = null;
            _canStop.OnNext(false);
        }

        public void NewFile()
        {
            Stop();
            Start(); // بلافاصله فایل تازه با timestamp ساخته می‌شود
        }

        public void Dispose() => Stop();
    }
}
