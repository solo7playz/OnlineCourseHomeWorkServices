using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkEntities.Services
{
    using HomeworkEntities.Repositories;
    using System;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class ReviewService
    {
        private readonly RewiewRepository _reviewRepository;

        public ReviewService(RewiewRepository reviewRepository)
        {
            _reviewRepository = reviewRepository;
        }

        public async Task<List<Review>> GetAllReviewsAsync()
        {
            try
            {
                return await _reviewRepository.GetAllReviewsAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении списка отзывов: {ex.Message}");
                throw;
            }
        }

        public async Task<Review> GetReviewByIdAsync(int id)
        {
            try
            {
                var review = await _reviewRepository.GetReviewByIdAsync(id);
                if (review == null)
                {
                    throw new ReviewNotFoundException($"Отзыв с ID {id} не найден.");
                }
                return review;
            }
            catch (ReviewNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при получении отзыва по ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> CreateReviewAsync(Review review)
        {
            try
            {
                await _reviewRepository.AddAsync(review);
                return true;
            }
            catch (InvalidReviewDataException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при создании отзыва: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> UpdateReviewAsync(int id, Review review)
        {
            try
            {
                var existingReview = await _reviewRepository.GetReviewByIdAsync(id);
                if (existingReview == null)
                {
                    throw new ReviewNotFoundException($"Отзыв с ID {id} не найден.");
                }

                existingReview.Rating = review.Rating;

                await _reviewRepository.UpdateAsync(existingReview);
                return true;
            }
            catch (ReviewNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при обновлении отзыва с ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteReviewAsync(int id)
        {
            try
            {
                var review = await _reviewRepository.GetReviewByIdAsync(id);
                if (review == null)
                {
                    throw new ReviewNotFoundException($"Отзыв с ID {id} не найден.");
                }

                await _reviewRepository.RemoveAsync(review);
                return true;
            }
            catch (ReviewNotFoundException)
            {
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении отзыва с ID {id}: {ex.Message}");
                throw;
            }
        }
    }

    public class ReviewNotFoundException : Exception
    {
        public ReviewNotFoundException(string message) : base(message) { }
    }

    public class InvalidReviewDataException : Exception
    {
        public InvalidReviewDataException(string message) : base(message) { }
    }
}
