namespace PerformantaAndLayerList.Input
{
    using System;
    using System.Collections.Generic;
    using static LeafletForBlazor.Map;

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
                    value = null!,
                    timestamp = now,
                    type = types[typeIndex]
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

}
