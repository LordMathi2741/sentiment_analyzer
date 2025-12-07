using System.Globalization;
using API.Dto;
using API.Response;

namespace API.Service;

public sealed class ClassifierService : IClassifierService
{
    public BaseResponse<PredictionDto> Classify(LLM.ConsoleApp.LLM.ModelInput input)
    {
        try
        {
            var prediction = LLM.ConsoleApp.LLM.Predict(input);
            var predictionResponse = new PredictionDto
            {
                Type = prediction.PredictedLabel >= 1 ? "Positive sentiment" : "Negative sentiment",
                Probability =
                    decimal.Parse(
                        (prediction.Score[
                            int.Parse(prediction.PredictedLabel.ToString(CultureInfo.InvariantCulture)
                        )] * 100)
                        .ToString("0.00"))
            };
            return new BaseResponse<PredictionDto>(predictionResponse);
        }
        catch (Exception ex)
        {
           return new BaseResponse<PredictionDto>(ex);
        }
    }
}