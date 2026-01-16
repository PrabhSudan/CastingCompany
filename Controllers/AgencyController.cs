using Microsoft.AspNetCore.Mvc;
using CastingCompany.Models.ViewModels.Agency;
using CastingCompany.Interface;
using System.Threading.Tasks;
using CastingCompany.Models.ViewModels.Influencers;

namespace CastingCompany.Controllers
{
    public class AgencyController : Controller
    {
        private readonly IApiService _service;
        public AgencyController(IApiService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var Agencies = await _service.GetAsync<List<InfluencerViewModel>>("api/influencer");
            return View(Agencies);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AgencyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

           await _service.PostAsync<AgencyViewModel,AgencyViewModel>("api/agency", model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            var agency = await _service.GetAsync<AgencyViewModel>($"api/agency/{id}");
            if (agency == null) 
                return NotFound();
            return View(agency);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(AgencyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            await _service.PutAsync($"api/agency/{model.Id}", model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var agency = await _service.GetAsync<AgencyViewModel>($"api/agency/{id}");
            if (agency == null) 
                return NotFound();
            return View(agency);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _service.DeleteAsync($"api/agency/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
