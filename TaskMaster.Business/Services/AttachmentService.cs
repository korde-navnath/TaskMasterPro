using TaskMaster.Business.Interfaces;
using TaskMaster.Contracts.Attachment;
using TaskMaster.DataAccess.Interfaces;
using TaskMaster.Domain.Entities;
using TaskMaster.Domain.Exceptions;

namespace TaskMaster.Business.Services
{
    public class AttachmentService : IAttachmentService
    {
        private readonly IAttachmentRepository _attachmentRepository;
        private readonly IWebHostEnvironment _environment;

        public AttachmentService(
            IAttachmentRepository attachmentRepository,
            IWebHostEnvironment environment)
        {
            _attachmentRepository = attachmentRepository;
            _environment = environment;
        }

        public async Task<IEnumerable<AttachmentResponseDto>> GetAllAsync()
        {
            var attachments = await _attachmentRepository.GetAllAsync();
            return attachments.Select(MapToResponseDto);
        }

        public async Task<IEnumerable<AttachmentResponseDto>> GetByTaskIdAsync(int taskId)
        {
            var attachments = await _attachmentRepository.GetByTaskIdAsync(taskId);
            return attachments.Select(MapToResponseDto);
        }

        public async Task<AttachmentResponseDto> GetByIdAsync(int id)
        {
            var attachment = await _attachmentRepository.GetByIdAsync(id);

            if (attachment == null)
                throw new NotFoundException($"Attachment with ID {id} not found.");

            return MapToResponseDto(attachment);
        }

        public async Task<AttachmentResponseDto> UploadAsync(CreateAttachmentDto dto, int userId)
        {
            if (dto.File == null || dto.File.Length == 0)
                throw new BadRequestException("File is required.");

            // Validate file size (5MB example)
            if (dto.File.Length > 5 * 1024 * 1024)
                throw new BadRequestException("File size cannot exceed 5MB.");

            // Validate extension
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".pdf", ".docx" };
            var extension = Path.GetExtension(dto.File.FileName).ToLower();

            if (!allowedExtensions.Contains(extension))
                throw new BadRequestException("Invalid file type.");

            // Create uploads folder if not exists
            var uploadsFolder = Path.Combine(_environment.WebRootPath, "uploads");

            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // Generate unique file name
            var uniqueFileName = $"{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save file physically
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.File.CopyToAsync(stream);
            }

            var attachment = new Attachment
            {
                TaskId = dto.TaskId,
                FileName = dto.File.FileName,
                FileUrl = $"/uploads/{uniqueFileName}",
                UploadedBy = userId,
                UploadedAt = DateTime.UtcNow
            };

            await _attachmentRepository.AddAsync(attachment);
            await _attachmentRepository.SaveChangesAsync();

            return MapToResponseDto(attachment);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var attachment = await _attachmentRepository.GetByIdAsync(id);

            if (attachment == null)
                throw new NotFoundException($"Attachment with ID {id} not found.");

            // Delete physical file
            var filePath = Path.Combine(_environment.WebRootPath, attachment.FileUrl.TrimStart('/'));

            if (File.Exists(filePath))
                File.Delete(filePath);

            _attachmentRepository.Delete(attachment);
            await _attachmentRepository.SaveChangesAsync();

            return true;
        }

        // ---------------------------
        // Private Mapper
        // ---------------------------

        private static AttachmentResponseDto MapToResponseDto(Attachment attachment)
        {
            return new AttachmentResponseDto
            {
                AttachmentId = attachment.AttachmentId,
                TaskId = attachment.TaskId,
                FileName = attachment.FileName,
                FileUrl = attachment.FileUrl,
                UploadedAt = attachment.UploadedAt,
                UploadedByName = attachment.UploadedByUser != null
                    ? $"{attachment.UploadedByUser.FirstName} {attachment.UploadedByUser.LastName}"
                    : string.Empty
            };
        }
    }
}
