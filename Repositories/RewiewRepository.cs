using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkEntities.Repositories
{
    class RewiewRepository
    {
        private readonly OnlineCoursesContext _db;

        public RewiewRepository(OnlineCoursesContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Review review)
        {
            await _db.Reviews.AddAsync(review);
            await _db.SaveChangesAsync();
        }

        public async Task RemoveAsync(Review review)
        {
            _db.Reviews.Remove(review);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Review>> GetAllReviewsAsync()
        {
            return await _db.Reviews.ToListAsync();
        }

        public async Task<Review> GetReviewByIdAsync(int id)
        {
            return await _db.Reviews.FindAsync(id);
        }

        public async Task UpdateAsync(Review review)
        {
            _db.Reviews.Update(review); 
            await _db.SaveChangesAsync();
        }
    }
}
