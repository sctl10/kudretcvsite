using KudretCvSite.Core.Entities;
using KudretCvSite.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KudretCvSite.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    public ContactController(IUnitOfWork unitOfWork) { _unitOfWork = unitOfWork; }

    [HttpPost]
    public async Task<IActionResult> SendMessage([FromBody] Message message) {
        await _unitOfWork.Repository<Message>().AddAsync(message);
        await _unitOfWork.CompleteAsync();
        return Ok(new { success = true, message = "Mesajınız başarıyla iletildi." });
    }

    [HttpGet, Authorize]
    public async Task<IActionResult> GetMessages() => Ok(new { success = true, data = (await _unitOfWork.Repository<Message>().GetAllAsync()).OrderByDescending(x => x.CreatedAt) });
}
