using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkEntities.Repositories
{
    class CourseRepository
    {
        private readonly OnlineCoursesContext _db;

        public CourseRepository(OnlineCoursesContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Course course)
        {
            await _db.Courses.AddAsync(course);
            await _db.SaveChangesAsync();
        }

        public async Task RemoveAsync(Course course)
        {
            _db.Courses.Remove(course);
            await _db.SaveChangesAsync();
        }

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            return await _db.Courses.ToListAsync();
        }

        public async Task<Course> GetCourseByIdAsync(int id)
        {
            return await _db.Courses.FindAsync(id);
        }

        public async Task UpdateAsync(Course course)
        {
            _db.Courses.Update(course);
            await _db.SaveChangesAsync();
        }
    }
}
