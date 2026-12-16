namespace PerformantaAndLayerList.Input
{
    using System;
    using System.Collections.Generic;
    using static LeafletForBlazor.Map;

    public class FleetProperties
    {
        public int batteryLevel { get; set; } = 0;
        public int wifiSignal { get; set; } = 0;
    }

    public class StreamPointGenerator
    {
        private readonly Random _random = new Random();
        private int _guidCounter = 0;


        public List<StreamPoint> Generate(int count, double xmin, double ymin, double xmax, double ymax, string[] types)
        {
            if (count <= 0)
                throw new ArgumentException("Count must be greater than zero.", nameof(count));

            if (types == null || types.Length == 0)
                throw new ArgumentException("Types array must contain at least one element.", nameof(types));

            var points = new List<StreamPoint>(count);
            var now = DateTime.Now;

            for (int i = 0; i < count; i++)
            {
                int typeIndex = i % types.Length;

                string type = types[typeIndex];
                object value;
                switch (type)
                {
                    case "Parties":
                        value = new Parties()
                        {
                            values = new List<int> { _random.Next(0, 100), _random.Next(0, 100), _random.Next(0, 100), _random.Next(0, 100) },
                            colors = new List<string> { "#FF0000", "#00FF00", "#0000FF", "yellow" },
                            labels = new List<string> { "A", "B", "C", "D" }
                        };
                        break;
                    case "Agricultural":
                    case "Courier":
                    case "Supervisor":
                        value = new Drone()
                        {
                            altitude = _random.Next(20, 800),
                            batteryLevel = _random.Next(0, 10),
                            fuel = _random.Next(0, 100),
                            wifiLevel = _random.Next(0, 3)
                        };
                        break;
                    default:
                        value = new object();
                        break;
                }

                var point = new StreamPoint
                {
                    guid = GetSequentialGuid(i),
                    coordinates = new Coordinates
                    {
                        xy = new double[]
                        {
                            _random.NextDouble() * (xmax - xmin) + xmin,
                            _random.NextDouble() * (ymax - ymin) + ymin
                        },
                        altitude = _random.NextDouble() * 100
                    },
                    value = value,
                    timestamp = now,
                    type = type
                };

                points.Add(point);
            }

            return points;
        }


        private Guid GetSequentialGuid(int index)
        {

            return new Guid($"00000000-0000-0000-0000-{index:X12}");
        }
    }

    public class Parties
    {
        public object values { get; set; } = Array.Empty<double>();
        public object labels { get; set; } = Array.Empty<string>();
        public object colors { get; set; } = Array.Empty<string>();
    }

    public class Drone
    {
        public double fuel { get; set; }
        public int batteryLevel { get; set; }
        public int wifiLevel { get; set; }
        public double altitude { get; set; }
    }

}
