using backend.Models;
using backend.Services;
using backend.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/analysis-requests")]
public class AnalysisRequestsController : ControllerBase
{
    private readonly IRequestService _service;

    public AnalysisRequestsController(IRequestService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AnalysisRequest>>> GetAll()
    {
        return Ok(await _service.GetAllAsync());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AnalysisRequest>> GetById(int id)
    {
        var request = await _service.GetByIdAsync(id);

        if (request == null)
            return NotFound(new { message = "Заявка не найдена" });

        return Ok(request);
    }

    [HttpPost]
    public async Task<ActionResult<object>> Create(
        [FromBody] CreateAnalysisRequestDto dto,
        [FromHeader(Name = "X-User-Id")] int userId)
    {
        if (userId <= 0)
            return BadRequest(new { message = "Не указан X-User-Id" });

        var title = dto.Title?.Trim() ?? "";
        var description = dto.Description?.Trim() ?? "";

        if (title.Length < 5 || title.Length > 80 ||
            description.Length < 10 || description.Length > 500 ||
            dto.CampaignId <= 0)
        {
            return BadRequest(new { message = "Проверьте данные заявки" });
        }

        if (!await _service.UserExistsAsync(userId))
            return BadRequest(new { message = "Пользователь не найден" });

        if (!await _service.CampaignExistsAsync(dto.CampaignId))
            return BadRequest(new { message = "Рекламная кампания не найдена" });

        dto.Title = title;
        dto.Description = description;

        var created = await _service.CreateAsync(dto, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = created.Id },
            new
            {
                created.Id,
                created.Number,
                created.Status
            });
    }

    [HttpPatch("{id:int}/assignee")]
    public async Task<ActionResult<AnalysisRequest>> AssignAnalyst(
        int id,
        [FromBody] AssignAnalystDto dto,
        [FromHeader(Name = "X-User-Id")] int userId)
    {
        if (userId <= 0)
            return BadRequest(new { message = "Не указан X-User-Id" });

        var request = await _service.GetByIdAsync(id);

        if (request == null)
            return NotFound(new { message = "Заявка не найдена" });

        if (request.Status != "New")
            return Conflict(new { message = "Нельзя назначить аналитика для начатой заявки" });

        if (!await _service.UserExistsAsync(dto.AssigneeUserId))
            return BadRequest(new { message = "Аналитик не найден" });

        await _service.AssignAnalystAsync(request, dto.AssigneeUserId);

        return Ok(request);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<AnalysisRequest>> ChangeStatus(
        int id,
        [FromBody] ChangeStatusDto dto,
        [FromHeader(Name = "X-User-Id")] int userId)
    {
        if (userId <= 0)
            return BadRequest(new { message = "Не указан X-User-Id" });

        var request = await _service.GetByIdAsync(id);

        if (request == null)
            return NotFound(new { message = "Заявка не найдена" });

        if (request.AssigneeUserId != userId)
            return Conflict(new { message = "Заявка не назначена текущему пользователю" });

        var allowedStatuses = new[]
        {
            "New", "InProgress", "Closed", "Cancelled"
        };

        if (!allowedStatuses.Contains(dto.Status))
            return BadRequest(new { message = "Недопустимый статус" });

        bool canChange = request.Status switch
        {
            "New" => dto.Status == "InProgress" || dto.Status == "Cancelled",
            "InProgress" => dto.Status == "Closed" || dto.Status == "Cancelled",
            _ => false
        };

        if (!canChange)
            return Conflict(new { message = "Недопустимый переход между статусами" });

        await _service.ChangeStatusAsync(request, dto.Status);

        return Ok(request);
    }
}
