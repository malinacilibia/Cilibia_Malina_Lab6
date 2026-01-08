using Cilibia_Malina_Lab6.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;

namespace Cilibia_Malina_Lab6.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Recommend(float userid, float movieid)
        {
            MovieRatingData movieRatingData = new MovieRatingData
            {
                userId = userid,
                movieId = movieid
            };

            if (userid > 0 && movieid > 0)
            {
                MLContext mlContext = new MLContext();

                string mlModelPath = Path.Combine(Environment.CurrentDirectory, "MovieRecommenderModel.mlnet");

                if (System.IO.File.Exists(mlModelPath))
                {
                    ITransformer mlModel = mlContext.Model.Load(mlModelPath, out _);

                    var predictionEngine = mlContext.Model.CreatePredictionEngine<MovieRatingData, MovieRatingPrediction>(mlModel);

                    var result = predictionEngine.Predict(movieRatingData);

                    float finalScore = float.IsNaN(result.Score) ? 0 : result.Score;

                    ViewBag.Score = finalScore;
                }
                else
                {
                    ViewBag.Error = "Modelul nu a fost gasit";
                }
            }

            return View(movieRatingData);
        }
    }
}