using KudretCvSite.Core.Entities;
using KudretCvSite.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KudretCvSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExperiencesController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    public ExperiencesController(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(new { success = true, data = (await _unitOfWork.Repository<Experience>().GetAllAsync()).OrderBy(x => x.DisplayOrder) });

    [HttpPost, Authorize]
    public async Task<IActionResult> Add([FromBody] Experience entity) { 
        var all = await _unitOfWork.Repository<Experience>().GetAllAsync();
        entity.DisplayOrder = all.Any() ? all.Max(x => x.DisplayOrder) + 1 : 1;
        await _unitOfWork.Repository<Experience>().AddAsync(entity); 
        await _unitOfWork.CompleteAsync(); 
        return Ok(new { success = true, data = entity }); 
    }

    [HttpPut("{id}"), Authorize]
    public async Task<IActionResult> Update(int id, [FromBody] Experience entity) {
        var existing = await _unitOfWork.Repository<Experience>().GetByIdAsync(id);
        if (existing == null) return NotFound();
        existing.Title = entity.Title; existing.Company = entity.Company; existing.StartDate = entity.StartDate; existing.EndDate = entity.EndDate; existing.IsCurrent = entity.IsCurrent; existing.Description = entity.Description;
        existing.DisplayOrder = entity.DisplayOrder;
        _unitOfWork.Repository<Experience>().Update(existing); await _unitOfWork.CompleteAsync(); return Ok(new { success = true });
    }

    [HttpDelete("{id}"), Authorize]
    public async Task<IActionResult> Delete(int id) {
        var existing = await _unitOfWork.Repository<Experience>().GetByIdAsync(id);
        if (existing == null) return NotFound();
        _unitOfWork.Repository<Experience>().Delete(existing); await _unitOfWork.CompleteAsync(); return Ok(new { success = true });
    }
}
