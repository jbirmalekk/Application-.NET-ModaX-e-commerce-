using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Models.Repositories
{
    public class ReviewRepository : IReviewRepository
    {
        readonly AppDbContext context;

        public ReviewRepository(AppDbContext context)
        {
            this.context = context;
        }

        public Review? GetById(int id)
        {
            return context.Reviews
                .Include(r => r.Product)
                .FirstOrDefault(r => r.ReviewId == id);
        }

        public IList<Review> GetByProductId(int productId, bool onlyApproved = true)
        {
            IQueryable<Review> query = context.Reviews
                .Where(r => r.ProductId == productId);

            if (onlyApproved)
            {
                query = query.Where(r => r.IsApproved);
            }

            return query.OrderByDescending(r => r.CreatedAt).ToList();
        }

        public IList<Review> GetAllPending()
        {
            return context.Reviews
                .Where(r => !r.IsApproved)
                .Include(r => r.Product)
                .OrderByDescending(r => r.CreatedAt)
                .ToList();
        }

        public bool HasUserReviewedProduct(int productId, string userId)
        {
            return context.Reviews
                .Any(r => r.ProductId == productId && r.UserId == userId);
        }

        public float GetAverageRating(int productId)
        {
            var reviews = context.Reviews
                .Where(r => r.ProductId == productId && r.IsApproved);

            if (!reviews.Any())
                return 0;

            return (float)reviews.Average(r => r.Rating);
        }

        public int GetReviewCount(int productId)
        {
            return context.Reviews
                .Count(r => r.ProductId == productId && r.IsApproved);
        }

        public void Add(Review review)
        {
            if (review == null) throw new ArgumentNullException(nameof(review));
            review.CreatedAt = DateTime.Now;
            context.Reviews.Add(review);
            context.SaveChanges();
        }

        public Review? Update(Review review)
        {
            if (review == null) throw new ArgumentNullException(nameof(review));
            var existing = context.Reviews.Find(review.ReviewId);
            if (existing != null)
            {
                existing.Rating = review.Rating;
                existing.Comment = review.Comment;
                context.SaveChanges();
            }
            return existing;
        }

        public void Delete(int id)
        {
            var review = context.Reviews.Find(id);
            if (review != null)
            {
                context.Reviews.Remove(review);
                context.SaveChanges();
            }
        }

        public void Approve(int id)
        {
            var review = context.Reviews.Find(id);
            if (review != null)
            {
                review.IsApproved = true;
                context.SaveChanges();
            }
        }

        public void Reject(int id)
        {
            Delete(id);
        }
    }
}

