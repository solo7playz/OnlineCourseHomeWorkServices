using HomeworkEntities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkEntities.Services
{
    public class CourseService
    {
        private readonly CourseRepository _courseRepository;

        public CourseService(CourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<List<Course>> GetAllCoursesAsync()
        {
            try
            {
                return await _courseRepository.GetAllCoursesAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении списка курсов: {ex.Message}");
                throw;
            }
        }

        public async Task<Course> GetCourseByIdAsync(int id)
        {
            try
            {
                var course = await _courseRepository.GetCourseByIdAsync(id);
                if (course == null)
                {
                    throw new CourseNotFoundException($"Курс с ID {id} не найден.");
                }
                return course;
            }
            catch (CourseNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении курса по ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CreateCourseAsync(Course course)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(course.Name))
                {
                    throw new InvalidCourseDataException("Название курса не может быть пустым.");
                }

                await _courseRepository.AddAsync(course);
                return true;
            }
            catch (InvalidCourseDataException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании курса: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateCourseAsync(int id, Course course)
        {
            try
            {
                var existingCourse = await _courseRepository.GetCourseByIdAsync(id);
                if (existingCourse == null)
                {
                    throw new CourseNotFoundException($"Курс с ID {id} не найден.");
                }

                existingCourse.Name = course.Name;
                existingCourse.Description = course.Description;

                await _courseRepository.UpdateAsync(existingCourse);
                return true;
            }
            catch (CourseNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении курса с ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            try
            {
                var course = await _courseRepository.GetCourseByIdAsync(id);
                if (course == null)
                {
                    throw new CourseNotFoundException($"Курс с ID {id} не найден.");
                }

                await _courseRepository.RemoveAsync(course);
                return true;
            }
            catch (CourseNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении курса с ID {id}: {ex.Message}");
                throw;
            }
        }
    }
    public class CourseNotFoundException : Exception
    {
        public CourseNotFoundException(string message) : base(message) { }
    }

    public class InvalidCourseDataException : Exception
    {
        public InvalidCourseDataException(string message) : base(message) { }
    }
}
