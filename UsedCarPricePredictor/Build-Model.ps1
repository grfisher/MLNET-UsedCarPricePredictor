# Create root folder
New-Item -ItemType Directory -Path MLNET-UsedCarPricePredictor | Out-Null
Set-Location MLNET-UsedCarPricePredictor

# Create training project
dotnet new console -n UsedCarPricePredictor

# Create folders
New-Item -ItemType Directory -Path UsedCarPricePredictor\Models | Out-Null
New-Item -ItemType Directory -Path UsedCarPricePredictor\Data | Out-Null

# Write CarData.cs
@"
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
"@ | Set-Content UsedCarPricePredictor\Models\CarData.cs

# Write CarPrediction.cs
@"
using Microsoft.ML.Data;

namespace UsedCarPricePredictor.Models
{
    public class CarPrediction
    {
        [ColumnName("Score")]
        public float PredictedPrice { get; set; }
    }
}
"@ | Set-Content UsedCarPricePredictor\Models\CarPrediction.cs

# Write Program.cs
@"
using Microsoft.ML;
using Microsoft.ML.Data;
using UsedCarPricePredictor.Models;

var mlContext = new MLContext();

string dataPath = Path.Combine("Data", "cars.csv");

IDataView dataView = mlContext.Data.LoadFromTextFile<CarData>(
    path: dataPath,
    hasHeader: true,
    separatorChar: ',');

var pipeline = mlContext.Transforms.Categorical.OneHotEncoding(
                    new[]
                    {
                        new InputOutputColumnPair("MakeEncoded", "Make"),
                        new InputOutputColumnPair("TransmissionEncoded", "Transmission")
                    })
                .Append(mlContext.Transforms.Concatenate(
                    "Features",
                    "MakeEncoded",
                    "TransmissionEncoded",
                    "Age",
                    "Mileage",
                    "EngineSize"))
                .Append(mlContext.Regression.Trainers.FastTree(
                    labelColumnName: "Price",
                    featureColumnName: "Features"));

var split = mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);

var model = pipeline.Fit(split.TrainSet);

mlContext.Model.Save(model, split.TrainSet.Schema, Path.Combine("Models", "model.zip"));

Console.WriteLine("model.zip created successfully.");
"@ | Set-Content UsedCarPricePredictor\Program.cs

# Create a placeholder CSV (you can replace it later)
"Make,Age,Mileage,EngineSize,Transmission,Price" | Set-Content UsedCarPricePredictor\Data\cars.csv

# Run training to generate model.zip
Set-Location UsedCarPricePredictor
dotnet run
Set-Location ..
