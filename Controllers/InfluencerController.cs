using CastingCompany.Interface;
using CastingCompany.Models.ViewModels.Influencers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace CastingCompany.Controllers
{
    public class InfluencerController : Controller
    {
        private readonly IApiService _service;
        public InfluencerController(IApiService service)
        {
            _service = service;
        }
        public async Task<IActionResult>Index()
        {
            var influencers = await _service.GetAsync<List<InfluencerViewModel>>("api/influencer");
            return View(influencers);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(InfluencerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            await _service.PostAsync<InfluencerViewModel,InfluencerViewModel>("api/influencer", model);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Update(Guid id)
        {
            var influencer = await _service.GetAsync<InfluencerViewModel>($"api/influencer/{id}");
            if (influencer == null)
                return NotFound();

            return View(influencer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(InfluencerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);
            await _service.PutAsync($"api/influencer/{model.Id}",model);
            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var influencer = await _service.GetAsync<InfluencerViewModel>($"api/influencer/{id}");
            if (influencer == null) return NotFound();

            return View(influencer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            await _service.DeleteAsync($"api/influencer/{id}");
            return RedirectToAction(nameof(Index));
        }
    }
}
