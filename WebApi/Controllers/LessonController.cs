using Application.DTOs.LessonDto;
using Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Controllers;

[Route("api/courses/{courseId:int}/lessons")]
[ApiController]
public class LessonController : BaseController
{
    private readonly ILessonService _lessonService;

    public LessonController(ILessonService lessonService)
    {
        _lessonService = lessonService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int courseId) 
    {
        var result = await _lessonService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id) 
    {
        var result = await _lessonService.GetByIdAsync(id);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result);
    }

    [Authorize(Roles = "Instructor")]
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateLessonDto dto) 
    {
        var result = await _lessonService.CreateAsync(dto);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result);
    }

    [Authorize(Roles = "Instructor")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateLessonDto dto) 
    {
        var result = await _lessonService.UpdateAsync(id, dto);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result);
    }

    [Authorize(Roles = "Admin,Instructor")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id) 
    {
        var result = await _lessonService.DeleteAsync(id);
        if (!result.IsSuccess) return HandleError(result);
        return Ok(result);
    }
}