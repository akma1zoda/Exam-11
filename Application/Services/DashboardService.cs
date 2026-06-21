using Application.DTOs.Dashboard;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Application.Services;

public class DashboardService(
    ICourseRepository courseRepository,
    IEnrollmentRepository enrollmentRepository,
    IReviewRepository reviewRepository,
    IUserRepository userRepository,
    ILogger<DashboardService> logger) : IDashboardService
{
    public async Task<DashboardSummaryDto> GetSummaryAsync()
    {
        try
        {
            var coursesQuery = await courseRepository.GetAllAsync();
            
            var enrollmentsQuery = await enrollmentRepository.GetAllAsync();
            
            var usersQuery = await userRepository.GetAllAsync();
            
            var reviewsQuery = await reviewRepository.GetAllAsync();
            
            var totalCourses = await coursesQuery.CountAsync();
            
            var publishedCourses = await coursesQuery.CountAsync(c => c.IsPublished);
            
            var totalEnrollments = await enrollmentsQuery.CountAsync();
            
            var activeEnrollments = await enrollmentsQuery.CountAsync(e => e.Status == EnrollmentStatus.Active);
            
            var completedEnrollments = await enrollmentsQuery.CountAsync(e => e.Status == EnrollmentStatus.Completed);
            
            var totalStudents = await usersQuery.CountAsync(u => u.Role == "Student");
            
            var totalInstructors = await usersQuery.CountAsync(u => u.Role == "Instructor");
            
            var totalReviews = await reviewsQuery.CountAsync();
            return new DashboardSummaryDto
            {
                TotalCourses = totalCourses,
                PublishedCourses = publishedCourses,
                TotalStudents = totalStudents,
                TotalInstructors = totalInstructors,
                TotalEnrollments = totalEnrollments,
                ActiveEnrollments = activeEnrollments,
                CompletedEnrollments = completedEnrollments,
                TotalReviews = totalReviews
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting dashboard summary");
            return new DashboardSummaryDto();
        }
    }

    public async Task<List<TopCourseDto>> GetTopCoursesAsync(int count = 10)
    {
        try
        {
            var enrollmentsQuery = await enrollmentRepository.GetAllAsync();

            var topCourses = await enrollmentsQuery
                .GroupBy(e => e.Course)
                .Select(g => new TopCourseDto
                {
                    CourseId = g.Key.Id,
                    Title = g.Key.Title,
                    InstructorName = g.Key.Instructor.FullName,
                    EnrollmentCount = g.Count(),
                    CompletedCount = g.Count(e => e.Status == EnrollmentStatus.Completed),
                    AverageRating = 0
                })
                .OrderByDescending(x => x.EnrollmentCount)
                .Take(count)
                .ToListAsync();

            return topCourses;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting top courses");
            return new List<TopCourseDto>();
        }
    }
}