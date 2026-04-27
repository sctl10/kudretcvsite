using KudretCvSite.Core.Entities;
using KudretCvSite.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KudretCvSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserProfileController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public UserProfileController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var profiles = await _unitOfWork.Repository<UserProfile>().GetAllAsync();
        var profile = profiles.FirstOrDefault();
        return Ok(new { data = profile });
    }

    [Authorize]
    [HttpPut]
    public async Task<IActionResult> Update(UserProfile profile)
    {
        var existingProfiles = await _unitOfWork.Repository<UserProfile>().GetAllAsync();
        var existing = existingProfiles.FirstOrDefault();

        if (existing == null)
        {
            await _unitOfWork.Repository<UserProfile>().AddAsync(profile);
        }
        else
        {
            existing.FullName = profile.FullName;
            existing.Title = profile.Title;
            existing.Bio = profile.Bio;
            existing.Email = profile.Email;
            existing.Phone = profile.Phone;
            existing.Location = profile.Location;
            existing.PhotoUrl = profile.PhotoUrl;
            existing.CvPdfUrl = profile.CvPdfUrl;
            existing.GithubUrl = profile.GithubUrl;
            existing.LinkedInUrl = profile.LinkedInUrl;
            
            _unitOfWork.Repository<UserProfile>().Update(existing);
        }

        await _unitOfWork.CompleteAsync();
        return Ok(new { message = "Profil güncellendi" });
    }
}
