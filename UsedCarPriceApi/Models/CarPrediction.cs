using Microsoft.ML.Data;

namespace UsedCarPricePredictor.Models
{
    public class CarPrediction
    {
        [ColumnName("Score")]
        public float PredictedPrice { get; set; }
    }
}
