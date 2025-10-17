using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkEntities.Repositories
{
    class StudentRepository
    {
        private readonly OnlineCoursesContext _db;

        public StudentRepository(OnlineCoursesContext db)
        {
            _db = db;
        }

        public async Task AddAsync(Student student)
        {
            await _db.Students.AddAsync(student);
            await _db.SaveChangesAsync();
        }
        public async Task RemoveAsync(Student student)
        {
            _db.Students.Remove(student);
            await _db.Students.SaveChangesAsync();
        }
        public async Task UpdateAsync(Student student)
        {
            await _db.Students.UpdateAsync(student);
            await _db.Students.SaveChangesAsync();
        }
        public async Task<List<Student>> GetAllStudentsAsync()
        {
            var students = await _db.Students.ToListAsync();
            return students;
        }
        public async Task<Student> GetStudentByIdAsync(int Id)
        {
            var student = await _db.Students.FindAsync(Id);
            return student;
        }
    }
}
