namespace OlefinsDashboard
{
    public class Metric
    {
        public string Name { get; set; } = "";
        public double FeedRate { get; set; }
        public string WaterChemistry { get; set; } = "";
        public string CoolingWaterChemistry { get; set; } = "";
        public double O2 { get; set; }
        public double FuelGasRate { get; set; }
        public double TotalFeed { get; set; }
        public double FlareFlow { get; set; }
    }
}
