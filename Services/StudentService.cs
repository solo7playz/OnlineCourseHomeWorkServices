using HomeworkEntities.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkEntities.Services
{
    public class StudentService
    {
        private readonly StudentRepository _studentRepository;

        public StudentService(StudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<List<Student>> GetAllStudentsAsync()
        {
            try
            {
                return await _studentRepository.GetAllStudentsAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении списка студентов: {ex.Message}");
                throw; 
            }
        }

        public async Task<Student> GetStudentByIdAsync(int id)
        {
            try
            {
                var student = await _studentRepository.GetStudentByIdAsync(id);
                if (student == null)
                {
                    throw new StudentNotFoundException($"Студент с ID {id} не найден.");
                }
                return student;
            }
            catch (StudentNotFoundException)
            {
                throw; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении студента по ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CreateStudentAsync(Student student)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(student.FirstName))
                {
                    throw new InvalidStudentDataException("Имя студента не может быть пустым.");
                }

                await _studentRepository.AddAsync(student);
                return true;
            }
            catch (InvalidStudentDataException)
            {
                throw; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании студента: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateStudentAsync(int id, Student student)
        {
            try
            {
                var existingStudent = await _studentRepository.GetStudentByIdAsync(id);
                if (existingStudent == null)
                {
                    throw new StudentNotFoundException($"Студент с ID {id} не найден.");
                }

                existingStudent.FirstName = student.FirstName;
                existingStudent.LastName = student.LastName;

                await _studentRepository.UpdateAsync(existingStudent);
                return true;
            }
            catch (StudentNotFoundException)
            {
                throw; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении студента с ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            try
            {
                var student = await _studentRepository.GetStudentByIdAsync(id);
                if (student == null)
                {
                    throw new StudentNotFoundException($"Студент с ID {id} не найден.");
                }

                await _studentRepository.RemoveAsync(student);
                return true;
            }
            catch (StudentNotFoundException)
            {
                throw; 
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении студента с ID {id}: {ex.Message}");
                throw;
            }
        }
    }

    public class StudentNotFoundException : Exception
    {
        public StudentNotFoundException(string message) : base(message) { }
    }

    public class InvalidStudentDataException : Exception
    {
        public InvalidStudentDataException(string message) : base(message) { }
    }
}
