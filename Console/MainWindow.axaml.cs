using Avalonia.Controls;
using System.Collections.Generic;

namespace OlefinsDashboard
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            var data = GetFurnaceData();
            System.Console.WriteLine($"Loaded {data.Count} furnace records");
            MetricsList.ItemsSource = data;
        }

        private List<FurnaceMetric> GetFurnaceData()
        {
            var data = new List<FurnaceMetric>
            {
                new FurnaceMetric { Name = "16WA", FeedRate = 22.3, WaterChemistry = "Normal", CoolingWaterChemistry = "Stable", O2 = 2.1, FuelGasRate = 12.4, TotalFeed = 24.5, FlareFlow = 1200 },
                new FurnaceMetric { Name = "16WB", FeedRate = 23.1, WaterChemistry = "Normal", CoolingWaterChemistry = "Stable", O2 = 2.3, FuelGasRate = 13.0, TotalFeed = 25.8, FlareFlow = 1150 },
                new FurnaceMetric { Name = "16WC", FeedRate = 21.9, WaterChemistry = "Slight High Na+", CoolingWaterChemistry = "Stable", O2 = 2.0, FuelGasRate = 11.8, TotalFeed = 23.7, FlareFlow = 1300 },
                new FurnaceMetric { Name = "17WA", FeedRate = 25.4, WaterChemistry = "Normal", CoolingWaterChemistry = "Stable", O2 = 2.4, FuelGasRate = 14.2, TotalFeed = 27.1, FlareFlow = 1100 },
                new FurnaceMetric { Name = "17WB", FeedRate = 26.0, WaterChemistry = "Normal", CoolingWaterChemistry = "Stable", O2 = 2.5, FuelGasRate = 15.0, TotalFeed = 28.0, FlareFlow = 1050 },
            };
            
            System.Console.WriteLine($"Created furnace data: {data[0].Name} - {data[0].FeedRate}");
            return data;
        }
    }

    public class FurnaceMetric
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

