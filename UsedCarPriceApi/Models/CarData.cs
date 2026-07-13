using Microsoft.ML.Data;

namespace UsedCarPricePredictor.Models
{
    public class CarData
    {
        [LoadColumn(0)] public string Make { get; set; }
        [LoadColumn(1)] public float Age { get; set; }
        [LoadColumn(2)] public float Mileage { get; set; }
        [LoadColumn(3)] public float EngineSize { get; set; }
        [LoadColumn(4)] public string Transmission { get; set; }
        [LoadColumn(5)] public float Price { get; set; }
    }
}
