using API.Dto;
using API.Response;

namespace API.Service;

public interface IClassifierService
{
    public BaseResponse<PredictionDto> Classify(LLM.ConsoleApp.LLM.ModelInput input);
}