using Application.Common;
using Application.DTOs.LessonDto;
using Application.Interfaces.Repository;
using Application.Interfaces.Services;
using Application.Results;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class LessonService(
    ILessonRepository lessonRepository,
    IMemoryCache cache,
    ILogger<LessonService> logger) : ILessonService
{
    public async Task<PagedResult<GetLessonDto>> GetAllAsync()
    {
        try
        {
            var query = await lessonRepository.GetAllAsync();
            var totalCount = await query.CountAsync();

            var lessons = await query
                .Select(l => new GetLessonDto
                {
                    Id = l.Id,
                    Title = l.Title,
                    Description = l.Description,
                    VideoUrl = l.VideoUrl,
                    Content = l.Content,
                    Order = l.Order,
                    DurationMinutes = l.DurationMinutes
                })
                .ToListAsync();

            return PagedResult<GetLessonDto>.Ok(lessons, totalCount, 1, totalCount);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error retrieving all lessons");
            throw;
        }
    }

    public async Task<PagedResult<GetLessonDto>> GetFilteredAsync(LessonFilterDto filter)
    {
        try
        {
            var query = await lessonRepository.GetAllAsync();

            query = query.Where(l => l.CourseId == filter.CourseId);

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var term = filter.SearchTerm.Trim().ToLower();
                query = query.Where(l => l.Title.ToLower().Contains(term));
            }

            var totalCount = await query.CountAsync();

            var lessons = await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(l => new GetLessonDto
                {
                    Id = l.Id,
                    Title = l.Title,
                    Description = l.Description,
                    VideoUrl = l.VideoUrl,
                    Content = l.Content,
                    Order = l.Order,
                    DurationMinutes = l.DurationMinutes
                })
                .ToListAsync();

            return PagedResult<GetLessonDto>.Ok(lessons, totalCount, filter.Page, filter.PageSize);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in GetFilteredAsync for lessons");
            throw;
        }
    }

    public async Task<Result<GetLessonDto?>> GetByIdAsync(int id)
    {
        try
        {
            var lesson = await lessonRepository.GetByIdAsync(id);
            if (lesson == null)
            {
                return Result<GetLessonDto?>.Fail("Lesson not found");
            }
            var dto = new GetLessonDto
            {
                Id = lesson.Id,
                Title = lesson.Title,
                Description = lesson.Description,
                VideoUrl = lesson.VideoUrl,
                Content = lesson.Content,
                Order = lesson.Order,
                DurationMinutes = lesson.DurationMinutes
            };

            return Result<GetLessonDto?>.Ok(dto);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error getting lesson by id {Id}", id);
            return Result<GetLessonDto?>.Fail("Error retrieving lesson");
        }
    }

    public async Task<Result<string>> CreateAsync(CreateLessonDto dto)
    {
        try
        {
            var lesson = new Lesson
            {
                Title = dto.Title,
                Description = dto.Description,
                VideoUrl = dto.VideoUrl,
                Content = dto.Content,
                Order = dto.Order,
                DurationMinutes = dto.DurationMinutes,
                CourseId = dto.CourseId
            };

            await lessonRepository.AddAsync(lesson);
            return Result<string>.Ok("Lesson created successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error creating lesson. DTO: {@Dto}", dto);
            return Result<string>.Fail("Error creating lesson");
        }
    }

    public async Task<Result<string>> UpdateAsync(int id, UpdateLessonDto dto)
    {
        try
        {
            var existing = await lessonRepository.GetByIdAsync(id);
            if (existing == null)
            {
                return Result<string>.Fail("Lesson not found");
            }
            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.VideoUrl = dto.VideoUrl;
            existing.Content = dto.Content;
            existing.Order = dto.Order;
            existing.DurationMinutes = dto.DurationMinutes;

            await lessonRepository.UpdateAsync(existing);
            return Result<string>.Ok("Lesson updated successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error updating lesson {Id}", id);
            return Result<string>.Fail("Error updating lesson");
        }
    }

    public async Task<Result<string>> DeleteAsync(int id)
    {
        try
        {
            var existing = await lessonRepository.GetByIdAsync(id);
            if (existing == null)
            {
                return Result<string>.Fail("Lesson not found");
            }
            await lessonRepository.DeleteAsync(existing);
            return Result<string>.Ok("Lesson deleted successfully");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error deleting lesson {Id}", id);
            return Result<string>.Fail("Error deleting lesson");
        }
    }
}