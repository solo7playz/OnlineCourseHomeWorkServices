using HomeworkEntities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkEntities.Services
{
    public class TeacherService
    {
        private readonly TeacherRepository _teacherRepository;

        public TeacherService(TeacherRepository teacherRepository)
        {
            _teacherRepository = teacherRepository;
        }

        public async Task<List<Teacher>> GetAllTeachersAsync()
        {
            try
            {
                return await _teacherRepository.GetAllTeachersAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении списка преподавателей: {ex.Message}");
                throw;
            }
        }

        public async Task<Teacher> GetTeacherByIdAsync(int id)
        {
            try
            {
                var teacher = await _teacherRepository.GetTeacherByIdAsync(id);
                if (teacher == null)
                {
                    throw new TeacherNotFoundException($"Преподаватель с ID {id} не найден.");
                }
                return teacher;
            }
            catch (TeacherNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении преподавателя по ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CreateTeacherAsync(Teacher teacher)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(teacher.FirstName))
                {
                    throw new InvalidTeacherDataException("Имя преподавателя не может быть пустым.");
                }

                await _teacherRepository.AddAsync(teacher);
                return true;
            }
            catch (InvalidTeacherDataException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании преподавателя: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateTeacherAsync(int id, Teacher teacher)
        {
            try
            {
                var existingTeacher = await _teacherRepository.GetTeacherByIdAsync(id);
                if (existingTeacher == null)
                {
                    throw new TeacherNotFoundException($"Преподаватель с ID {id} не найден.");
                }

                existingTeacher.FirstName = teacher.FirstName;
                existingTeacher.LastName = teacher.LastName;

                await _teacherRepository.UpdateAsync(existingTeacher);
                return true;
            }
            catch (TeacherNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении преподавателя с ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteTeacherAsync(int id)
        {
            try
            {
                var teacher = await _teacherRepository.GetTeacherByIdAsync(id);
                if (teacher == null)
                {
                    throw new TeacherNotFoundException($"Преподаватель с ID {id} не найден.");
                }

                await _teacherRepository.RemoveAsync(teacher);
                return true;
            }
            catch (TeacherNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении преподавателя с ID {id}: {ex.Message}");
                throw;
            }
        }
    }

    public class TeacherNotFoundException : Exception
    {
        public TeacherNotFoundException(string message) : base(message) { }
    }

    public class InvalidTeacherDataException : Exception
    {
        public InvalidTeacherDataException(string message) : base(message) { }
    }
}
