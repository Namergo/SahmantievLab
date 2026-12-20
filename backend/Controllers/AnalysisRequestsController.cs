
using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;
using backend.Dtos;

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
    public ActionResult<IReadOnlyList<AnalysisRequest>> GetAll()
    {
        return Ok(_service.GetAll());
    }

    [HttpGet("{id:int}")]
    public ActionResult<AnalysisRequest> GetById(int id)
    {
        var request = _service.GetById(id);

        if (request == null)
            return NotFound(new { message = "Заявка не найдена" });

        return Ok(request);
    }

    [HttpPost]
    public ActionResult<object> Create(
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

        dto.Title = title;
        dto.Description = description;

        var created = _service.Create(dto, userId);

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
    public ActionResult<AnalysisRequest> AssignAnalyst(
        int id,
        [FromBody] AssignAnalystDto dto,
        [FromHeader(Name = "X-User-Id")] int userId)
    {
        if (userId <= 0)
            return BadRequest(new { message = "Не указан X-User-Id" });

        var request = _service.GetById(id);

        if (request == null)
            return NotFound(new { message = "Заявка не найдена" });

        if (request.Status != "New")
            return Conflict(new { message = "Нельзя назначить аналитика для начатой заявки" });

        _service.AssignAnalyst(request, dto.AssigneeUserId);

        return Ok(request);
    }

    [HttpPatch("{id:int}/status")]
    public ActionResult<AnalysisRequest> ChangeStatus(
        int id,
        [FromBody] ChangeStatusDto dto,
        [FromHeader(Name = "X-User-Id")] int userId)
    {
        if (userId <= 0)
            return BadRequest(new { message = "Не указан X-User-Id" });

        var request = _service.GetById(id);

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

        _service.ChangeStatus(request, dto.Status);

        return Ok(request);
    }
}
