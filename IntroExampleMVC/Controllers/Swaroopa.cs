using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IntroExampleMVC.Controllers
{
    public class Swaroopa : Controller
    {
        // GET: Swaroopa
        public ActionResult Index()
        {
            return View();
        }

        // GET: Swaroopa/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: Swaroopa/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Swaroopa/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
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

        // GET: Swaroopa/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Swaroopa/Edit/5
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

        // GET: Swaroopa/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Swaroopa/Delete/5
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
