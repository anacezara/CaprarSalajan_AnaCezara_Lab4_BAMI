using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using static CaprarSalajan_AnaCezaraLab4.TimePredictionModel;

namespace CaprarSalajan_AnaCezaraLab4.Controllers
{
    public class TimePredictionController : Controller
    {
        public IActionResult Time(ModelInput input)
        {
            // Load the model
            MLContext mlContext = new MLContext();
            // Create prediction engine related to the loaded trained model
            ITransformer mlModel =
                mlContext.Model.Load(@"TimePredictionModel.mlnet", out var modelInputSchema);
            var predEngine = mlContext.Model
                .CreatePredictionEngine<ModelInput, ModelOutput>(mlModel);
            // Predict trip time
            ModelOutput result = predEngine.Predict(input);
            ViewBag.Time = result.Score;
            return View(input);
        }
    }
}
