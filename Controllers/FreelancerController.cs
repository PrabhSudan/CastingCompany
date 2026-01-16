using CastingCompany.Interface;
using CastingCompany.Models.ViewModels.Freelancer;
using Microsoft.AspNetCore.Mvc;

namespace CastingCompany.Controllers
{
    public class FreelancerController : Controller
    {
        private readonly IApiService _service;
        public FreelancerController(IApiService service)
        {
            _service = service;
        }
        public IActionResult Index()
        {
            var freelancers = _service.GetAsync<List<object>>("api/freelancer");
            return View(freelancers);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(FreelancerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            await _service.PostAsync<object, object>("api/freelancer", model);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            var freelancer = await _service.GetAsync<object>($"api/freelancer/{id}");
            if (freelancer == null)
                return NotFound();
            return View(freelancer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(FreelancerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            await _service.PutAsync($"api/freelancer/{ model.Id }", model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var freelancer = await _service.GetAsync<object>($"api/freelancer/{id}");
            if (freelancer == null)
                return NotFound();
            return View(freelancer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _service.DeleteAsync($"api/freelancer/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
