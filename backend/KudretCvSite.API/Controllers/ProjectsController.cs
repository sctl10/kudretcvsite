using KudretCvSite.Core.Entities;
using KudretCvSite.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KudretCvSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public ProjectsController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetProjects()
    {
        var projects = await _unitOfWork.Repository<Project>().GetAllAsync();
        return Ok(new { success = true, data = projects.OrderBy(p => p.DisplayOrder) });
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> AddProject([FromBody] Project project)
    {
        var all = await _unitOfWork.Repository<Project>().GetAllAsync();
        project.DisplayOrder = all.Any() ? all.Max(x => x.DisplayOrder) + 1 : 1;
        await _unitOfWork.Repository<Project>().AddAsync(project);
        await _unitOfWork.CompleteAsync();
        return Ok(new { success = true, data = project, message = "Proje eklendi." });
    }

    [HttpPut("{id}")]
    [Authorize]
    public async Task<IActionResult> UpdateProject(int id, [FromBody] Project project)
    {
        var existingProject = await _unitOfWork.Repository<Project>().GetByIdAsync(id);
        if (existingProject == null) return NotFound(new { success = false, message = "Bulunamadı." });

        existingProject.Title = project.Title;
        existingProject.Description = project.Description;
        existingProject.ThumbnailUrl = project.ThumbnailUrl;
        existingProject.DemoUrl = project.DemoUrl;
        existingProject.GithubUrl = project.GithubUrl;
        existingProject.DisplayOrder = project.DisplayOrder;
        existingProject.Tags = project.Tags;

        _unitOfWork.Repository<Project>().Update(existingProject);
        await _unitOfWork.CompleteAsync();
        
        return Ok(new { success = true, data = existingProject, message = "Proje güncellendi." });
    }

    [HttpDelete("{id}")]
    [Authorize]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var existingProject = await _unitOfWork.Repository<Project>().GetByIdAsync(id);
        if (existingProject == null) return NotFound(new { success = false, message = "Bulunamadı." });

        _unitOfWork.Repository<Project>().Delete(existingProject);
        await _unitOfWork.CompleteAsync();

        return Ok(new { success = true, message = "Proje silindi." });
    }
}
