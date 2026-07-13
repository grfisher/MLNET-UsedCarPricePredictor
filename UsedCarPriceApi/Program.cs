using Microsoft.Extensions.ML;
using UsedCarPricePredictor.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPredictionEnginePool<CarData, CarPrediction>()
    .FromFile(modelName: "CarPriceModel", filePath: "Models/model.zip", watchForChanges: true);

var app = builder.Build();

app.MapPost("/predict", (CarData input, PredictionEnginePool<CarData, CarPrediction> pool) =>
{
    var prediction = pool.Predict(modelName: "CarPriceModel", input);
    return Results.Ok(new { PredictedPrice = prediction.PredictedPrice });
});

app.Run();
