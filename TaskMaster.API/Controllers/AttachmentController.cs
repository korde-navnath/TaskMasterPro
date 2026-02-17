using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskMaster.Business.Interfaces;
using TaskMaster.Contracts.Attachment;

namespace TaskMaster.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttachmentController : ControllerBase
    {
        private readonly IAttachmentService _attachmentService;

        public AttachmentController(IAttachmentService attachmentService)
        {
            _attachmentService = attachmentService;
        }

        // ---------------------------------------
        // Get All Attachments
        // ---------------------------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var attachments = await _attachmentService.GetAllAsync();
            return Ok(attachments);
        }

        // ---------------------------------------
        // Get Attachment By Id
        // ---------------------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var attachment = await _attachmentService.GetByIdAsync(id);
            return Ok(attachment);
        }

        // ---------------------------------------
        // Get Attachments By Task
        // ---------------------------------------
        [HttpGet("task/{taskId}")]
        public async Task<IActionResult> GetByTaskId(int taskId)
        {
            var attachments = await _attachmentService.GetByTaskIdAsync(taskId);
            return Ok(attachments);
        }

        // ---------------------------------------
        // Upload Attachment
        // ---------------------------------------
        [HttpPost]
        public async Task<IActionResult> Upload([FromForm] CreateAttachmentDto dto)
        {
            // Extract UserId from JWT
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return Unauthorized("Invalid token.");

            int userId = int.Parse(userIdClaim.Value);

            var result = await _attachmentService.UploadAsync(dto, userId);

            return CreatedAtAction(
                nameof(GetById),
                new { id = result.AttachmentId },
                result);
        }

        // ---------------------------------------
        // Delete Attachment
        // ---------------------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _attachmentService.DeleteAsync(id);
            return NoContent();
        }
    }
}
