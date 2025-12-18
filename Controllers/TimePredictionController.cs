using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using static CaprarSalajan_AnaCezaraLab4.TimePredictionModel;

namespace CaprarSalajan_AnaCezaraLab4.Controllers
{
    public class TimePredictionController : Controller
    {
        [HttpGet]
        public IActionResult Time()
        {
            ViewBag.Time = null;
            return View(new TimePredictionModel.ModelInput
            {
                Payment_type = "CSH"
            });
        }

        [HttpPost]
        public IActionResult Time(ModelInput input)
        {
            var result = TimePredictionModel.Predict(input);
            ViewBag.Time = result.Score;

            return View(input);
        }
    }
}
