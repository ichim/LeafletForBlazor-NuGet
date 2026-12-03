namespace PerformantaAndLayerList.Input
{
    using System.Timers;
    using static LeafletForBlazor.Map;
    using Timer = System.Timers.Timer;

    public class FleetSimulator : IDisposable
    {
        private readonly List<StreamPoint> _fleet;
        private readonly int _pointsToUpdate;
        private readonly double _averageSpeed;
        private readonly Random _random = new();
        private readonly object _lock = new();
        private Timer? _timer;


        public event EventHandler<List<StreamPoint>>? OnPositionUpdated;

        public FleetSimulator(
            List<StreamPoint> fleet,
            int pointsToUpdate,
            double averageSpeed,
            TimeSpan updateInterval)
        {
            _fleet = fleet ?? throw new ArgumentNullException(nameof(fleet));

            if (pointsToUpdate <= 0 || pointsToUpdate >= fleet.Count)
                throw new ArgumentException(
                    $"Must be between 1 and {fleet.Count - 1}.", nameof(pointsToUpdate));

            _pointsToUpdate = pointsToUpdate;
            _averageSpeed = averageSpeed;
            UpdateInterval = updateInterval;
        }

        public TimeSpan UpdateInterval { get; }
        public bool IsRunning { get; private set; }


        public void Start()
        {
            if (IsRunning) return;

            IsRunning = true;
            _timer = new Timer(UpdateInterval.TotalMilliseconds)
            {
                AutoReset = true
            };
            _timer.Elapsed += OnTimerElapsed;
            _timer.Start();


            DoUpdate();
        }


        public void Stop()
        {
            IsRunning = false;
            _timer?.Stop();
            _timer?.Dispose();
            _timer = null;
        }

        private void OnTimerElapsed(object? sender, ElapsedEventArgs e) => DoUpdate();

        private void DoUpdate()
        {
            List<StreamPoint> updated;

            lock (_lock)
            {

                var selectedIndices = new HashSet<int>();
                while (selectedIndices.Count < _pointsToUpdate)
                    selectedIndices.Add(_random.Next(_fleet.Count));

                updated = new List<StreamPoint>(_pointsToUpdate);
                double timeHours = UpdateInterval.TotalHours;

                foreach (int index in selectedIndices)
                {
                    var point = _fleet[index];


                    double factor = 0.8 + _random.NextDouble() * 0.4; // 0.8 … 1.2
                    double speed = _averageSpeed * factor;
                    double distance = speed * timeHours;


                    double angle = _random.NextDouble() * 2.0 * Math.PI;


                    point.coordinates.xy[0] += distance * Math.Cos(angle);
                    point.coordinates.xy[1] += distance * Math.Sin(angle);
                    point.timestamp = DateTime.UtcNow;

                    updated.Add(point);
                }
            }


            OnPositionUpdated?.Invoke(this, updated);
        }

        public void Dispose()
        {
            Stop();
            _timer?.Dispose();
        }
    }

}
