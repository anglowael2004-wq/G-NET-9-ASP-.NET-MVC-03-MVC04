using gym.bll.Servers.Interface;
using gym.bll.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace gym.Pl.Controllers
{
    public class Sessioncontoller : Controller
    {
        private readonly Isessionservice isessionservice;

        public Sessioncontoller(Isessionservice isessionservice)
        {
            this.isessionservice = isessionservice;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var session = await isessionservice.GetSessionsaysan(ct);
            return View(session);
        }
        [HttpGet]
        public async Task<IActionResult> create()
        {
            await drobtown();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> create(CreateSessionViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            { await drobtown();
                return View(model);

            }
            var result = await isessionservice.Createsessionaysan(model, ct);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "Create session";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.error;
            await drobtown();
            return View(result);
        }
        public async Task drobtown()
        {
            ViewBag.Trainers = new SelectList(await isessionservice.Gettrainersaysan(), "Id", "Name");
            ViewBag.catoger = new SelectList(await isessionservice.Getcategoryaysan(), "Id", "CategoryName");
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var result = await isessionservice.getsessionbyidasyan(id, ct);
            if (result.Success)
                return View(result.value);
            else
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));

            }
        }
        [HttpGet]
        public async Task<IActionResult> edit(int id, CancellationToken ct)
        {
            var result = await isessionservice.Getupdatesessionbyidasyan(id, ct);
            if (result.Success)
            {
                ViewBag.Trainers = new SelectList(await isessionservice.Gettrainersaysan(), "Id", "Name");
                return View(result.value);
            }
            else
            {
                TempData["ErrorMessage"] = result.error;
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        public async Task<IActionResult> edit(int id, CancellationToken ct, UpdateSessionViewModel model)
        {
            if (ModelState.IsValid)
            {
                ViewBag.Trainers = new SelectList(await isessionservice.Gettrainersaysan(), "Id", "Name");
                return View(model);
            }
            var ruselt = await isessionservice.Updatesessionasyan(id, model, ct);
            if (ruselt.Success)
            {
                TempData["SuccessMessage"] = "edit to session";
                return RedirectToAction(nameof(Index));
            }
            else
            {

                ViewBag.Trainers = new SelectList(await isessionservice.Gettrainersaysan(), "Id", "Name");
                TempData["ErrorMessage"] = ruselt.error;
                return View(model);
            }
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id, CancellationToken ct)
        {
            var ruselt = await isessionservice.getsessionbyidasyan(id);
            if (ruselt.Success)
            {
                return View(ruselt.value);
            }
            else
            {
                TempData["ErrorMessage"] = ruselt.error;
                return RedirectToAction(nameof(Index));
            }
        }
        [HttpPost]
        public async Task<IActionResult>deleteconform(int id, CancellationToken ct)
        {
            var reuslt=await isessionservice.REmovesession(id, ct);
            TempData[reuslt.Success ? "SuccessMessage" : "ErrorMessage"] = reuslt.Success ? "session deleted" : reuslt.error;
            return RedirectToAction(nameof(Index));
        }
        

     }   
}


    

