using Application.Common;
using Application.DTOs.EnrollmentDto;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class EnrollmentService(
    IEnrollmentRepository enrollmentRepository,
    IMemoryCache cache,
    ILogger<EnrollmentService> logger) : IEnrollmentService
{
    private const string AllEnrollmentsCacheKey = "enrollments_all";

    public async Task<PagedResult<GetEnrollmentDto>> GetAllAsync()
    {
        try
        {
            var query = await enrollmentRepository.GetAllAsync();
            var totalCount = await query.CountAsync();

            var enrollments = await query
                .Select(e => new GetEnrollmentDto
                {
                    Id = e.Id,
                    CourseId = e.CourseId,
                    CourseTitle = e.Course.Title,
                    StudentId = e.StudentId,
                    StudentName = e.Student.User.FullName,
                    EnrolledAt = e.EnrolledAt,
                    CompletedAt = e.CompletedAt,
                    Status = e.Status.ToString(),
                    ProgressPercent = e.ProgressPercent
                })
                .ToListAsync();

            var result = PagedResult<GetEnrollmentDto>.Ok(enrollments, totalCount, 1, totalCount);
            cache.Set(AllEnrollmentsCacheKey, result, TimeSpan.FromMinutes(5));

            return result;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all enrollments");
            throw;
        }
    }

    public async Task<PagedResult<GetEnrollmentDto>> GetFilteredAsync(EnrollmentFilterDto filter)
    {
        try
        {
            var query = await enrollmentRepository.GetAllAsync();

            if (filter.CourseId.HasValue)
            {
                query = query.Where(e => e.CourseId == filter.CourseId.Value);
            }
            if (filter.StudentId.HasValue)
            {
                query = query.Where(e => e.StudentId == filter.StudentId.Value);
            }
            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                query = query.Where(e => e.Status.ToString() == filter.Status);
            }
            var totalCount = await query.CountAsync();

            var enrollments = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(e => new GetEnrollmentDto
                {
                    Id = e.Id,
                    CourseId = e.CourseId,
                    CourseTitle = e.Course.Title,
                    StudentId = e.StudentId,
                    StudentName = e.Student.User.FullName,
                    EnrolledAt = e.EnrolledAt,
                    CompletedAt = e.CompletedAt,
                    Status = e.Status.ToString(),
                    ProgressPercent = e.ProgressPercent
                })
                .ToListAsync();

            return PagedResult<GetEnrollmentDto>.Ok(enrollments, totalCount, filter.Page, filter.PageSize);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetFilteredAsync for enrollments");
            throw;
        }
    }

    public async Task<Result<GetEnrollmentDto?>> GetByIdAsync(int id)
    {
        try
        {
            var enrollment = await enrollmentRepository.GetByIdAsync(id);
            if (enrollment == null)
            {
                return Result<GetEnrollmentDto?>.Fail("Enrollment not found");
            }
            var dto = new GetEnrollmentDto
            {
                Id = enrollment.Id,
                CourseId = enrollment.CourseId,
                CourseTitle = enrollment.Course.Title,
                StudentId = enrollment.StudentId,
                StudentName = enrollment.Student.User.FullName,
                EnrolledAt = enrollment.EnrolledAt,
                CompletedAt = enrollment.CompletedAt,
                Status = enrollment.Status.ToString(),
                ProgressPercent = enrollment.ProgressPercent
            };

            return Result<GetEnrollmentDto?>.Ok(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting enrollment by id {Id}", id);
            return Result<GetEnrollmentDto?>.Fail("Error retrieving enrollment");
        }
    }

    public async Task<Result<string>> CreateAsync(CreateEnrollmentDto dto)
    {
        try
        {
            var enrollment = new Enrollment
            {
                CourseId = dto.CourseId,
                StudentId = dto.StudentId,
                Status = EnrollmentStatus.Active
            };

            await enrollmentRepository.AddAsync(enrollment);
            cache.Remove(AllEnrollmentsCacheKey);

            return Result<string>.Ok("Enrollment created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating enrollment. DTO: {@Dto}", dto);
            return Result<string>.Fail("Error creating enrollment");
        }
    }

    public async Task<Result<string>> UpdateAsync(int id, UpdateEnrollmentDto dto)
    {
        try
        {
            var existing = await enrollmentRepository.GetByIdAsync(id);
            if (existing == null)
            {
                return Result<string>.Fail("Enrollment not found");
            }
            existing.ProgressPercent = dto.ProgressPercent;
            existing.Status = Enum.Parse<EnrollmentStatus>(dto.Status);

            await enrollmentRepository.UpdateAsync(existing);
            cache.Remove(AllEnrollmentsCacheKey);

            return Result<string>.Ok("Enrollment updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating enrollment {Id}", id);
            return Result<string>.Fail("Error updating enrollment");
        }
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        try
        {
            var existing = await enrollmentRepository.GetByIdAsync(id);
            if (existing == null)
            {
                return Result<string>.Fail("Enrollment not found");
            }
            await enrollmentRepository.DeleteAsync(existing);
            cache.Remove(AllEnrollmentsCacheKey);

            return Result<string>.Ok("Enrollment deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting enrollment {Id}", id);
            return Result<string>.Fail("Error deleting enrollment");
        }
    }
}