using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2.Models.Repositories;

namespace WebApplication2.Controllers
{
    [Authorize(Roles = "Admin,Manager")]
    public class ReviewController : Controller
    {
        private readonly IReviewRepository _reviewRepository;

        public ReviewController(IReviewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        // GET: ReviewController
        public ActionResult Index()
        {
            var pendingReviews = _reviewRepository.GetAllPending();
            return View(pendingReviews);
        }

        // POST: ReviewController/Approve/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Approve(int id)
        {
            _reviewRepository.Approve(id);
            TempData["SuccessMessage"] = "Avis approuvé avec succès.";
            return RedirectToAction(nameof(Index));
        }

        // POST: ReviewController/Reject/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Reject(int id)
        {
            _reviewRepository.Reject(id);
            TempData["SuccessMessage"] = "Avis rejeté et supprimé.";
            return RedirectToAction(nameof(Index));
        }
    }
}



