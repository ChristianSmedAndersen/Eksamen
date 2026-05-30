using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ReEksamenOpgave2.Models;
using System.Text.Json;

namespace ReEksamenOpgave2.Controllers
{
    public class FilmController : Controller
    {
        // GET: FilmController
        
        HttpClient HC = new HttpClient();
        public ActionResult Index()
        {
            var nyeIndstillingerTilAflæsningAfFilm = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            string APIAdressen = HC.GetStringAsync("https://localhost:7010/api/Films").Result;
            List<Film> filmListen = JsonSerializer.Deserialize<List<Film>>(APIAdressen, nyeIndstillingerTilAflæsningAfFilm);
            return View(filmListen);
        }

        // GET: FilmController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: FilmController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: FilmController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Film nyFilm)
        {

            var tilføjelseAfFilm = await HC.PostAsJsonAsync("https://localhost:7010/api/Films/", nyFilm);
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FilmController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: FilmController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: FilmController/Delete/5
        public ActionResult Delete(int id)
        {
            var tilføjelseAfFilm = HC.DeleteAsync("https://localhost:7010/api/Films/" + id);

            return RedirectToAction(nameof(Index));
        }

        // POST: FilmController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
