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

var predictions = model.Transform(split.TestSet);

var metrics = mlContext.Regression.Evaluate(predictions, labelColumnName: "Price");

Console.WriteLine($"R^2: {metrics.RSquared}");
Console.WriteLine($"RMSE: {metrics.RootMeanSquaredError}");

mlContext.Model.Save(model, split.TrainSet.Schema, Path.Combine("Models", "model.zip"));

var engine = mlContext.Model.CreatePredictionEngine<CarData, CarPrediction>(model);

var sample = new CarData
{
    Make = "Toyota",
    Age = 5,
    Mileage = 62000,
    EngineSize = 2.5f,
    Transmission = "Automatic"
};

var prediction = engine.Predict(sample);

Console.WriteLine($"Predicted price: {prediction.PredictedPrice:C}");
