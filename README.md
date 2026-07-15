# ML.NET Used Car Price Predictor

This repository contains a sample ML.NET solution for predicting used car prices.

## Projects

- `UsedCarPricePredictor/`
  - Training project
  - Contains the dataset, model training code, and model definition
- `UsedCarPriceApi/`
  - ASP.NET Core Web API project
  - Serves the trained ML model for price prediction

## Getting Started

### Prerequisites

- .NET 10 SDK
- PowerShell (for the training script)

### Train the model

From the `UsedCarPricePredictor` folder:

```powershell
cd UsedCarPricePredictor
.\Build-Model.ps1
```

### Run the API

From the `UsedCarPriceApi` folder:

```powershell
cd UsedCarPriceApi
dotnet run
```

From the root folder`MLNET-UsedCarPricePredictor`:

```powershell
.\Build-Model.ps1
dotnet run
```

Then send requests to the API using the included `UsedCarPriceApi.http` file or any HTTP client.

## Project Structure

- `UsedCarPricePredictor/Data/cars.csv` - sample dataset
- `UsedCarPricePredictor/Models/CarData.cs` - input features for training
- `UsedCarPricePredictor/Models/CarPrediction.cs` - model output schema
- `UsedCarPriceApi/Models/CarData.cs` - API request model
- `UsedCarPriceApi/Models/CarPrediction.cs` - API response model

## Walkthrough: how to create this application

This app is actually two parts:

1. UsedCarPricePredictor — trains an ML.NET model from car data
2. UsedCarPriceApi — loads the saved model and exposes a prediction endpoint

---

## 1. Build the training project

### a. Create the project
- Create a new console app: `dotnet new console -n UsedCarPricePredictor`
- Add an `ML.NET` package if needed, e.g. `dotnet add package Microsoft.ML`

### b. Add the data model classes
Create CarData.cs:
- defines input features: `Make`, `Age`, `Mileage`, `EngineSize`, `Transmission`, `Price`

Create CarPrediction.cs:
- defines output: `PredictedPrice`

### c. Add the training logic
In Program.cs, implement:
- `new MLContext()`
- load CSV from `Data/cars.csv`
- define a pipeline:
  - one-hot encode `Make` and `Transmission`
  - concatenate features into `Features`
  - train regression with `FastTree`
- split into training/test sets
- fit the model
- evaluate metrics
- save the model to `Models/model.zip`

### d. Add the dataset
Put your training CSV at cars.csv.

### e. Run it
From UsedCarPricePredictor:
- `dotnet run`

That generates model.zip.

---

## 2. Create the API project

### a. Create the web API
- `dotnet new webapi -n UsedCarPriceApi`
- This generates Program.cs, `launchSettings.json`, and UsedCarPriceApi.csproj

### b. Add the ML integration package
From UsedCarPriceApi:
- `dotnet add package Microsoft.Extensions.ML`

### c. Add matching model classes
Use the same `CarData` and `CarPrediction` shapes in Models
- `CarData` should match the training input schema
- `CarPrediction` should expose `PredictedPrice`

### d. Configure the API to load the saved model
In Program.cs, add:
- `builder.Services.AddPredictionEnginePool<CarData, CarPrediction>()`
- `.FromFile(modelName: "CarPriceModel", filePath: "Models/model.zip", watchForChanges: true)`

Then add a POST endpoint:
- `app.MapPost("/predict", (CarData input, PredictionEnginePool<CarData, CarPrediction> pool) => ...)`

This endpoint:
- receives JSON input
- calls `pool.Predict(...)`
- returns the predicted price

---

## 3. Copy the trained model into the API

After training:
- copy model.zip
- into `UsedCarPriceApi/Models/model.zip`

The API expects the model file there.

---

## 4. Run and test the API

From UsedCarPriceApi:
- `dotnet run`

Then send a POST request to `/predict` with JSON like:

```json
{
  "make": "Toyota",
  "age": 5,
  "mileage": 62000,
  "engineSize": 2.5,
  "transmission": "Automatic"
}
```

It responds with:
- `PredictedPrice`

---

## Summary of what each piece does

- Build-Model.ps1
  - trains the ML model
  - evaluates it
  - saves `model.zip`
  - is not the web API

- Program.cs
  - loads `model.zip`
  - exposes `/predict`

- `CarData` and `CarPrediction`
  - define the input and output contract for both training and API

If you want, I can also turn this into a single “create app from scratch” checklist with exact commands.

## Notes

- The repository is already initialized with git and pushed to GitHub.
- Update `appsettings.json` if you need custom API settings.

## License

This project is licensed under the MIT License. See `LICENSE` for details.
