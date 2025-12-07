namespace API.Dto;

public record PredictionDto
{
    public string Type { get; set; }
    public decimal Probability { get; set; }
}