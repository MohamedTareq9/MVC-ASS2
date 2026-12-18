using Microsoft.AspNetCore.Mvc;
using MVC_ASS2.repositories.Classes;
using MVC_ASS2.repositories.Interfaces;

namespace MVC_ASS2.Controllers
{
    public class PlanController : Controller
    {
        private readonly IplanRepository planRepository;
        private readonly IMemberShipRepository memberShipRepository;

        public PlanController([FromKeyedServices("plan")] IplanRepository planRepository, [FromKeyedServices("membership")]IMemberShipRepository memberShipRepository)//مهم
        {
            this.planRepository = planRepository;
            this.memberShipRepository = memberShipRepository;
        }

        public IActionResult index()
        {
            var plans = planRepository.GetAllPlansAsync();
            return View(plans);
        }
        [HttpGet]
        public async Task<IActionResult> dit([FromRoute] int id,CancellationToken ct = default)
        { 
            if (id <= 0)
            {
                TempData[key: "ErrorMessage"] = "ID is invalid";

                return RedirectToAction("index");
            }
            var plan = await planRepository.GetPlanById(id);
            if (plan == null || !plan.IsActive)
            {
                TempData[key: "ErrorMessage"] = "Plan is NULL OR NON ACTIVE";
                return RedirectToAction("index");
            }
            var isregistered = await memberShipRepository.AnyAsync(m => m.PlanId == id&& m.EndDate > DateTime.Now);
            if (isregistered)
            {
                TempData[key: "ErrorMessage"] = "Plan is Run";


                return RedirectToAction("index");

            }
            else
            {
                return View(plan);
            }

        }



    }
}
