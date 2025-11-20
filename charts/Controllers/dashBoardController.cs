using charts.Models;
using Microsoft.AspNetCore.Mvc;
using static charts.Models.SerieChart;

namespace charts.Controllers
{
    public class dashBoardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public JsonResult DataChart()
        {
            return Json(ChartStorage.Data);
        }

        [HttpPost]
        public IActionResult AddPoint(int x, int y, int z)
        {
            ChartStorage.Data.Add(new SerieChart(x, y, z));

            return RedirectToAction("Index");
        }
    }
}