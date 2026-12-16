using static LeafletForBlazor.Map;

namespace PerformanceSigmaDrone.Input.data
{
    public class Appearances
    {

        public SigmaDroneChart agriculturalDrone = new SigmaDroneChart()
        {
            title = "Agricultural",
            dimension = 20,
            visibilityZoomLevels = new VisibilityZoomLevels() { minZoomLevel = 0, maxZoomLevel = 100 },
            moreThan180DegreesWith = 30,
            increaseScaleFactorOnMouseover = 1.8,
            opacity = 0.6,
            wifiIndicator = new WiFiIndicator()
            {
                paramOrLevel = "${wifiLevel}",
                size = 10
            },
            batteryIndicator = new BatteryIndicator()
            {
                paramOrLevel = "${batteryLevel}"
            },
            crownIndicators = new List<SigmaDroneObject>()
                {
                        new SigmaDroneCrownScale()
                    {
                        label = "x 1 km/h",
                        valueStart = 0,
                        valueStop = 120,
                        paramOrValue = 100,
                        percentageOfTheEntireCrown = 50,
                        backgroundColor = "#f8f8ff"
                    },

                }
        };

        public SigmaDroneChart courierDrone = new SigmaDroneChart()
        {
            title = "Courier",
            dimension = 20,
            visibilityZoomLevels = new VisibilityZoomLevels() { minZoomLevel = 0, maxZoomLevel = 100 },
            moreThan180DegreesWith = 30,
            increaseScaleFactorOnMouseover = 1.8,
            opacity = 0.6,
            wifiIndicator = new WiFiIndicator()
            {
                paramOrLevel = "${wifiSignal}",
                size = 10
            },
            batteryIndicator = new BatteryIndicator()
            {
                paramOrLevel = "${batteryLevel}"
            },
            crownIndicators = new List<SigmaDroneObject>()
                {
                        new SigmaDroneCrownScale()
                    {
                        label = "x 1 km/h",
                        valueStart = 0,
                        valueStop = 120,
                        paramOrValue = 100,
                        percentageOfTheEntireCrown = 50,
                        backgroundColor = "#f8f8ff"
                    },
                    new SigmaDroneCrownPercent()
                    {
                        backgroundColor = "azure",
                        fillColor = "red",
                        haloText = true,
                        label = "Battery",
                        paramOrValue = 20,
                        percentageOfTheEntireCrown = 50,
                        valueStart = 0,
                        valueStop = 100
                    }
                }
        };

        public SigmaDroneChart supervisorDrone = new SigmaDroneChart()
        {
            title = "Supervisor",
            dimension = 20,
            visibilityZoomLevels = new VisibilityZoomLevels() { minZoomLevel = 0, maxZoomLevel = 100 },
            moreThan180DegreesWith = 60,
            increaseScaleFactorOnMouseover = 1.8,
            opacity = 0.6,
            wifiIndicator = new WiFiIndicator()
            {
                paramOrLevel = "${wifiSignal}",
                size = 10
            },
            batteryIndicator = new BatteryIndicator()
            {
                paramOrLevel = "${batteryLevel}"
            },
            crownIndicators = new List<SigmaDroneObject>()
                {
                     new SigmaDroneCrownDiscrete()
                    {
                        backgroundColor = "azure",

                        haloText = true,
                        label = "Fuel",

                        percentageOfTheEntireCrown = 30,

                       labels = ["min","med", "max"],
                        colors = ["red", "yellow", "green"],
                        percentageValues = [30,40,30],
                        paramOrIndex = 1
                    },
                        new SigmaDroneCrownScale()
                    {
                        label = "x 1 km/h",
                        valueStart = 0,
                        valueStop = 120,
                        paramOrValue = "${altitude}",
                        percentageOfTheEntireCrown = 40,
                        backgroundColor = "#f8f8ff"
                    },
                    new SigmaDroneCrownPercent()
                    {
                        backgroundColor = "azure",
                        fillColor = "indigo",
                        haloText = true,
                        label = "Battery",
                        paramOrValue = "${batteryLevel}",
                        percentageOfTheEntireCrown = 30,
                        valueStart = 0,
                        valueStop = 100
                    }
                }
        };


        public PointStyle tempStyle = new PointStyle()
        {
            radius = 10,
            color = "red",
            fillColor = "indigo",
            weight = 2,
            fillOpacity = 0.6,
            title = "Temperature"
        };

        public PieChart pieChart = new PieChart()
        {
            dimension = 20,
            visibilityZoomLevels = new VisibilityZoomLevels() { minZoomLevel = 0, maxZoomLevel = 100 },
            opacity = 0.6,
            expandedIndex = 1,
            paramOrColors = "${colors}",
            paramOrValues = "${values}",
            paramOrLabels = "${labels}",
            increaseScaleFactorOnMouseover = 1.8
        };
        public GaugeChart gaugeChart = new GaugeChart()
        {
            heightCircularCrown = 10,
            label = "Gauge",
            paramOrValueStart = 0,
            paramOrValueStop = 10,
            paramOrValue = 5,
            dimension = 20,
            opacity = 0.6,
            increaseScaleFactorOnMouseover = 1.8
        };
        public QuarterGaugeFillChart quarterGaugeFillChart = new QuarterGaugeFillChart()
        {
            fillingColor = "red",
            fillPanel = "white",
            label = "Quarter Gauge",
            paramOrValueStart = 0,
            paramOrValueStop = 10,
            paramOrValue = 5,
            dimension = 20,
            opacity = 0.6,
            increaseScaleFactorOnMouseover = 1.8
        };
        public QuarterGaugeScaleAndPercentChart quarterGaugeScaleAndPercentChart = new QuarterGaugeScaleAndPercentChart()
        {
            fillingColor = "red",
            fillPanel = "white",
            label = "Quarter Gauge",
            paramOrValueStart = 0,
            paramOrValueStop = 10,
            paramOrValue = 5,
            dimension = 20,
            opacity = 0.6,
            increaseScaleFactorOnMouseover = 1.8
        };
        public QuartersCharts quartersCharts = new QuartersCharts()
        {
            dimension = 20,
            increaseScaleFactorOnMouseover = 1.8,
            opacity = 0.6,
            title = "Quarter Charts",
            quartersCharts = new List<QuarterObject> {
                new QuarterGaugeFillChartBase(){
                     fillingColor = "red",
            fillPanel = "white",
            label = "Quarter Gauge",
            paramOrValueStart = 0,
            paramOrValueStop = 10,
            paramOrValue = 5,
                },
                new QuarterGaugeScaleAndPercentChartBase(){
                            fillingColor = "red",
            fillPanel = "white",
            label = "Quarter Gauge",
            paramOrValueStart = 0,
            paramOrValueStop = 10,
            paramOrValue = 5,
                }
            }
        };


    }
}
