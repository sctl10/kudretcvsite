using KudretCvSite.Core.Entities;
using KudretCvSite.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KudretCvSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SkillsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public SkillsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetSkills()
    {
        var skills = await _unitOfWork.Repository<Skill>().GetAllAsync();
        return Ok(new { success = true, data = skills.OrderBy(s => s.DisplayOrder) });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddSkill([FromBody] Skill skill)
    {
        var all = await _unitOfWork.Repository<Skill>().GetAllAsync();
        skill.DisplayOrder = all.Any() ? all.Max(x => x.DisplayOrder) + 1 : 1;
        await _unitOfWork.Repository<Skill>().AddAsync(skill);
        await _unitOfWork.CompleteAsync();
        return Ok(new { success = true, data = skill, message = "Yetenek eklendi." });
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateSkill(int id, [FromBody] Skill skill)
    {
        var existingSkill = await _unitOfWork.Repository<Skill>().GetByIdAsync(id);
        if (existingSkill == null) return NotFound(new { success = false, message = "Bulunamadı." });

        existingSkill.Name = skill.Name;
        existingSkill.Category = skill.Category;
        existingSkill.Percentage = skill.Percentage;
        existingSkill.DisplayOrder = skill.DisplayOrder;
        existingSkill.IconUrl = skill.IconUrl;

        _unitOfWork.Repository<Skill>().Update(existingSkill);
        await _unitOfWork.CompleteAsync();
        
        return Ok(new { success = true, data = existingSkill, message = "Yetenek güncellendi." });
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteSkill(int id)
    {
        var existingSkill = await _unitOfWork.Repository<Skill>().GetByIdAsync(id);
        if (existingSkill == null) return NotFound(new { success = false, message = "Bulunamadı." });

        _unitOfWork.Repository<Skill>().Delete(existingSkill);
        await _unitOfWork.CompleteAsync();

        return Ok(new { success = true, message = "Yetenek silindi." });
    }
}
