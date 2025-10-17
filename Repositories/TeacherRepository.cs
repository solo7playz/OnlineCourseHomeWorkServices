using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkEntities.Repositories
{
    class TeacherRepository
    {
        private readonly OnlineCoursesContext _db;

        public TeacherRepository(OnlineCoursesContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Teacher teacher)
        {
            await _db.Teachers.AddAsync(teacher);
            await _db.SaveChangesAsync();
        }
        public async Task RemoveAsync(Teacher teacher)
        {
            _db.Teachers.Remove(teacher);
            await _db.Teachers.SaveChangesAsync();
        }
        public async Task UpdateAsync(Teacher teacher)
        {
            await _db.Teachers.UpdateAsync(teacher);
            await _db.Teachers.SaveChangesAsync();
        }
        public async Task<List<Teacher>> GetAllTeachersAsync()
        {
            var teachers = await _db.Teachers.ToListAsync();
            return teachers;
        }
        public async Task<Teacher> GetTeacherByIdAsync(int Id)
        {
            var teacher = await _db.Teachers.FindAsync(Id);
            return teacher;
        }
    }
}
