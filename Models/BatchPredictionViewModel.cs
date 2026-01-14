using static CaprarSalajan_AnaCezaraLab4.PricePredictionModel;

namespace CaprarSalajan_AnaCezaraLab4.Models
{
    public class BatchPredictionViewModel
    {
        public IFormFile? File { get; set; }
        // Rezultatele (predicțiile) pentru fiecare rând din fișier
        public List<ModelOutput>? Predictions { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
