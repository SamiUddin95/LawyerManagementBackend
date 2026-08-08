using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Lawyer.Repository.Enums;
using Lawyer.Repository.Entities;
using Lawyer.Repository.Entities.Data;
using Lawyer.Service.Interfaces;
using Lawyer.Web.Models;
using Lawyer.Web.Models.dto;

namespace Lawyer.Web.Controllers
{
    [EnableCors("AllowFrontend")]
    [ApiController]
    [Route("api/[controller]")]
    public class CaseInfosController : ControllerBase
    {
        private readonly ICaseInfoService _service;
        private readonly ICaseNoteService _noteService;
        private readonly AppDbContext _context;
        public CaseInfosController(ICaseInfoService service, ICaseNoteService noteService, AppDbContext context)
        {
            _service = service;
            _noteService = noteService;
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var result = await _service.GetAllAsync(pageNumber, pageSize);
                return Ok(ApiResponse<object>.Success(new
                {
                    items = result.Items,
                    totalCount = result.TotalCount,
                    pageNumber = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }

        // Admin API - Get all cases with user and lawyer names
        [HttpGet("admin/list")]
        public async Task<IActionResult> GetAllWithDetails(int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var result = await _service.GetAllWithDetailsAsync(pageNumber, pageSize);
                return Ok(ApiResponse<object>.Success(new
                {
                    items = result.Items,
                    totalCount = result.TotalCount,
                    pageNumber = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var item = await _service.GetByIdAsync(id);
                if (item == null) return NotFound(ApiResponse<string>.Error("CaseInfo not found", 404));

                var notes = string.IsNullOrWhiteSpace(item.CaseId)
                    ? new System.Collections.Generic.List<caseNoteDTO>()
                    : await _noteService.GetAllByCaseIdAsync(item.CaseId);

                // Get user name and lawyer name for display
                var userName = item.UserId.HasValue
                    ? _context.Users.Where(u => u.Id == item.UserId.Value).Select(u => u.FullName).FirstOrDefault()
                    : null;
                var lawyerName = item.LawyerId.HasValue
                    ? _context.LawyerInfos.Where(l => l.Id == item.LawyerId.Value).Select(l => l.FirstName + " " + l.LastName).FirstOrDefault()
                    : null;

                var caseInfoWithDetails = new
                {
                    item.Id,
                    item.CaseId,
                    item.CaseType,
                    item.Date,
                    item.UserId,
                    UserName = userName,
                    item.LawyerId,
                    LawyerName = lawyerName,
                    item.SubmissionMethod,
                    item.File_Location,
                    item.File_Path,
                    item.Appointment_Type,
                    item.AppointmentDate,
                    item.Status,
                    item.CaseNumber,
                    item.Court,
                    CourtName = item.Court,
                    item.ScheduleStatus,
                    item.NextHearing,
                    HearingDate = item.NextHearing,
                    item.Under_Section,
                    item.Advocate,
                    item.Advocate2,
                    item.CreatedBy,
                    item.CreatedOn,
                    item.UpdatedBy,
                    item.UpdatedOn
                };

                return Ok(ApiResponse<object>.Success(new
                {
                    caseInfo = caseInfoWithDetails,
                    notes = notes
                }, 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }

        //Mobile API
        [HttpGet("by-user/{userId:int}")]
        public async Task<IActionResult> GetByUserId(int userId, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var result = await _service.GetByUserIdAsync(userId, pageNumber, pageSize);

                var caseIds = result.Items
                    .Where(c => !string.IsNullOrWhiteSpace(c.CaseId))
                    .Select(c => c.CaseId!)
                    .ToList();

                var allNotes = caseIds.Count > 0
                    ? await _noteService.GetAllByCaseIdsAsync(caseIds)
                    : new List<caseNoteDTO>();

                var notesLookup = allNotes.GroupBy(n => n.CaseId)
                    .ToDictionary(g => g.Key!, g => g.ToList());

                var items = result.Items.Select(c => new
                {
                    caseInfo = c,
                    notes = notesLookup.TryGetValue(c.CaseId ?? "", out var n) ? n : new List<caseNoteDTO>()
                });

                return Ok(ApiResponse<object>.Success(new
                {
                    items,
                    totalCount = result.TotalCount,
                    pageNumber = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }
        // Mobile Api
        [HttpGet("by-lawyer/{lawyerId:int}")]
        public async Task<IActionResult> GetByLawyerId(int lawyerId, int pageNumber = 1, int pageSize = 10)
        {
            try
            {
                var result = await _service.GetByLawyerIdAsync(lawyerId, pageNumber, pageSize);

                var caseIds = result.Items
                    .Where(c => !string.IsNullOrWhiteSpace(c.CaseId))
                    .Select(c => c.CaseId!)
                    .ToList();

                var allNotes = caseIds.Count > 0
                    ? await _noteService.GetAllByCaseIdsAsync(caseIds)
                    : new List<caseNoteDTO>();

                var notesLookup = allNotes.GroupBy(n => n.CaseId)
                    .ToDictionary(g => g.Key!, g => g.ToList());

                var items = result.Items.Select(c => new
                {
                    caseInfo = c,
                    notes = notesLookup.TryGetValue(c.CaseId ?? "", out var n) ? n : new List<caseNoteDTO>()
                });

                return Ok(ApiResponse<object>.Success(new
                {
                    items,
                    totalCount = result.TotalCount,
                    pageNumber = result.PageNumber,
                    pageSize = result.PageSize,
                    totalPages = result.TotalPages
                }, 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }

        public class CreateCaseRequest
        {
            public int? LawyerId { get; set; }
            public CaseType CaseType { get; set; }
            public SubmissionMethod SubmissionMethod { get; set; }
            public AppointmentType Appointment_Type { get; set; }
            public DateTime? AppointmentDate { get; set; }
            public IFormFile? File { get; set; }
            public string? CaseNumber { get; set; }
            public string? Court { get; set; }
            public string? Under_Section { get; set; }
            public string? Advocate { get; set; }
        }

        //Mobile API
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create([FromForm] CreateCaseRequest req)
        {
            try
            {
                var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)
                                  ?? User.FindFirst("sub");
                if (userIdClaim == null || !int.TryParse(userIdClaim.Value, out var userId))
                    return Unauthorized(ApiResponse<string>.Error("Invalid token: userId missing", 401));

                var fullName = User.FindFirst("name")?.Value ?? userId.ToString();

                if (req.Appointment_Type == AppointmentType.WalkIn && req.AppointmentDate == null)
                    return BadRequest(ApiResponse<string>.Error("AppointmentDate is required when AppointmentType is WalkIn.", 400));

                string? fileLocation = null;
                string? filePath = null;

                if (req.SubmissionMethod == SubmissionMethod.UploadDocument)
                {
                    if (req.File == null || req.File.Length == 0)
                        return BadRequest(ApiResponse<string>.Error("A file is required when SubmissionMethod is UploadDocument.", 400));

                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", fullName);
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(req.File.FileName)}";
                    var fullPath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(fullPath, FileMode.Create))
                        await req.File.CopyToAsync(stream);

                    fileLocation = $"Uploads/{fullName}";
                    filePath = Path.Combine("Uploads", fullName, fileName).Replace("\\", "/");
                }

                var dto = new caseInfoDTO
                {
                    CaseId = $"CASE-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpper()}",
                    Date = DateTime.UtcNow,
                    UserId = userId,
                    LawyerId = req.LawyerId,
                    CaseType = req.CaseType,
                    SubmissionMethod = req.SubmissionMethod,
                    File_Location = fileLocation,
                    File_Path = filePath,
                    Appointment_Type = req.Appointment_Type,
                    AppointmentDate = req.AppointmentDate,
                    Status = CaseStatus.Pending,
                    CaseNumber = req.CaseNumber,
                    Court = req.Court,
                    Under_Section = req.Under_Section,
                    Advocate = req.Advocate,
                    CreatedBy = fullName
                };

                var created = await _service.CreateAsync(dto);
                return Ok(ApiResponse<object>.Success(created, 201));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<string>.Error(ex.Message, 400));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }

        public class UpdateCaseRequest
        {
            public int? LawyerId { get; set; }
            public string? CaseNumber { get; set; }
            public string? Court { get; set; }
            public string? ScheduleStatus { get; set; }
            public DateTime? NextHearing { get; set; }
            public string? Under_Section { get; set; }
            public string? Advocate { get; set; }
            public string? Advocate2 { get; set; }
            public string? Notes { get; set; }
        }

        public class ScrapeCaseRequest
        {
            public int DistrictId { get; set; }
            public string CaseNo { get; set; } = string.Empty;
            public string CaseYear { get; set; } = string.Empty;
            public string? CaseDescription { get; set; }
            public string? CaseId { get; set; }
        }

        // API - Scrape case details from district court website
        [HttpPost("scrape")]
        public async Task<IActionResult> ScrapeCaseDetails([FromBody] ScrapeCaseRequest req)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(req.CaseNo) || string.IsNullOrWhiteSpace(req.CaseYear))
                    return BadRequest(ApiResponse<string>.Error("CaseNo and CaseYear are required", 400));

                var (caseInfo, caseNotes) = await _service.ScrapeCaseDetailsAsync(req.DistrictId, req.CaseNo, req.CaseYear, req.CaseDescription);

                // Save scraped notes to database if notes exist and CaseId is provided
                if (caseNotes != null && caseNotes.Count > 0 && !string.IsNullOrEmpty(req.CaseId))
                {
                    foreach (var note in caseNotes)
                    {
                        // Set required fields for the note
                        note.CaseId = req.CaseId;
                        note.CreatedBy = User.FindFirst("name")?.Value ?? "system";
                        note.CreatedOn = DateTime.UtcNow;
                        note.UpdatedBy = "system";
                        note.UpdatedOn = DateTime.UtcNow;

                        await _noteService.CreateAsync(note);
                    }
                }

                return Ok(ApiResponse<object>.Success(new
                {
                    caseInfo,
                    caseNotes
                }, 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }

        // Admin API - Update case info (assign lawyer, update case details)
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateCaseRequest req)
        {
            try
            {
                var fullName = User.FindFirst("name")?.Value ?? "system";

                var existing = await _service.GetByIdAsync(id);
                if (existing == null) return NotFound(ApiResponse<string>.Error("CaseInfo not found", 404));

                var dto = new caseInfoDTO
                {
                    Id = id,
                    CaseId = existing.CaseId,
                    CaseType = existing.CaseType,
                    Date = existing.Date,
                    UserId = existing.UserId,
                    LawyerId = req.LawyerId,
                    SubmissionMethod = existing.SubmissionMethod,
                    File_Location = existing.File_Location,
                    File_Path = existing.File_Path,
                    Appointment_Type = existing.Appointment_Type,
                    AppointmentDate = existing.AppointmentDate,
                    Status = CaseStatus.Approved,
                    CaseNumber = req.CaseNumber,
                    Court = req.Court,
                    ScheduleStatus = req.ScheduleStatus,
                    NextHearing = req.NextHearing,
                    Under_Section = req.Under_Section,
                    Advocate = req.Advocate,
                    Advocate2 = req.Advocate2,
                    UpdatedBy = fullName
                };

                var updated = await _service.UpdateAsync(dto);
                if (updated == null) return NotFound(ApiResponse<string>.Error("CaseInfo not found", 404));

                if (!string.IsNullOrWhiteSpace(req.Notes) && !string.IsNullOrWhiteSpace(updated.CaseId))
                {
                    var noteDto = new caseNoteDTO
                    {
                        CaseId = updated.CaseId,
                        Date = DateTime.UtcNow,
                        Notes = req.Notes,
                        CreatedBy = fullName
                    };
                    await _noteService.CreateAsync(noteDto);
                }

                return Ok(ApiResponse<object>.Success(new
                {
                    caseInfo = updated,
                    editableFields = new
                    {
                        LawyerId = updated.LawyerId,
                        CaseNumber = updated.CaseNumber,
                        Court = updated.Court,
                        NextHearing = updated.NextHearing,
                        ScheduleStatus = updated.ScheduleStatus,
                        Under_Section = updated.Under_Section,
                        Advocate = updated.Advocate
                    }
                }, 200));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ApiResponse<string>.Error(ex.Message, 400));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }

        // Admin API - Reject case
        [HttpPut("{id:int}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            try
            {
                var fullName = User.FindFirst("name")?.Value ?? "system";

                var existing = await _service.GetByIdAsync(id);
                if (existing == null) return NotFound(ApiResponse<string>.Error("CaseInfo not found", 404));

                existing.Status = CaseStatus.Rejected;
                existing.UpdatedBy = fullName;

                var updated = await _service.UpdateAsync(existing);
                if (updated == null) return NotFound(ApiResponse<string>.Error("CaseInfo not found", 404));

                return Ok(ApiResponse<object>.Success(updated, 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }

        // Admin API - Complete case
        [HttpPut("{id:int}/complete")]
        public async Task<IActionResult> Complete(int id)
        {
            try
            {
                var fullName = User.FindFirst("name")?.Value ?? "system";

                var existing = await _service.GetByIdAsync(id);
                if (existing == null) return NotFound(ApiResponse<string>.Error("CaseInfo not found", 404));

                existing.Status = CaseStatus.Disposed;
                existing.UpdatedBy = fullName;

                var updated = await _service.UpdateAsync(existing);
                if (updated == null) return NotFound(ApiResponse<string>.Error("CaseInfo not found", 404));

                return Ok(ApiResponse<object>.Success(updated, 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var ok = await _service.DeleteAsync(id);
                if (!ok) return NotFound(ApiResponse<string>.Error("CaseInfo not found", 404));
                return Ok(ApiResponse<string>.Success("CaseInfo deleted successfully", 200));
            }
            catch (Exception ex)
            {
                return StatusCode(500, ApiResponse<string>.Error(ex.Message));
            }
        }
    }
}
