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

## Notes

- The repository is already initialized with git and pushed to GitHub.
- Update `appsettings.json` if you need custom API settings.

## License

This project is licensed under the MIT License. See `LICENSE` for details.
