using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Lawyer.Repository.Entities;
using Lawyer.Repository.Entities.Data;
using Lawyer.Repository.Interfaces;
using Lawyer.Web.Models.dto;

namespace Lawyer.Repository.Implementations
{
    public class CaseNoteRepository : ICaseNoteRepository
    {
        private readonly AppDbContext _context;
        public CaseNoteRepository(AppDbContext context)
        {
            _context = context;
        }

        private static caseNoteDTO MapToDto(CaseNote n) => new caseNoteDTO
        {
            Id = n.Id,
            CaseId = n.CaseId,
            Date = n.Date,
            Notes = n.Notes,
            CreatedBy = n.CreatedBy,
            CreatedOn = n.CreatedOn,
            UpdatedBy = n.UpdatedBy,
            UpdatedOn = n.UpdatedOn
        };

        public async Task<PagedResult<caseNoteDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.CaseNotes.AsNoTracking();
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(n => n.CreatedOn)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(n => MapToDto(n))
                .ToListAsync();

            return new PagedResult<caseNoteDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<caseNoteDTO?> GetByIdAsync(int id)
        {
            var n = await _context.CaseNotes.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            return n == null ? null : MapToDto(n);
        }

        public async Task<PagedResult<caseNoteDTO>> GetByCaseIdAsync(string caseId, int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.CaseNotes.AsNoTracking()
                .Where(n => n.CaseId == caseId);
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(n => n.CreatedOn)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(n => MapToDto(n))
                .ToListAsync();

            return new PagedResult<caseNoteDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<List<caseNoteDTO>> GetAllByCaseIdAsync(string caseId)
        {
            return await _context.CaseNotes.AsNoTracking()
                .Where(n => n.CaseId == caseId)
                .OrderByDescending(n => n.CreatedOn)
                .Select(n => MapToDto(n))
                .ToListAsync();
        }

        public async Task<List<caseNoteDTO>> GetAllByCaseIdsAsync(List<string> caseIds)
        {
            return await _context.CaseNotes.AsNoTracking()
                .Where(n => n.CaseId != null && caseIds.Contains(n.CaseId))
                .OrderByDescending(n => n.CreatedOn)
                .Select(n => MapToDto(n))
                .ToListAsync();
        }

        public async Task<caseNoteDTO> AddAsync(caseNoteDTO dto)
        {
            var entity = new CaseNote
            {
                CaseId = dto.CaseId,
                Date = dto.Date,
                Notes = dto.Notes,
                CreatedBy = dto.CreatedBy ?? "system",
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = dto.UpdatedBy ?? "system",
                UpdatedOn = DateTime.UtcNow
            };
            await _context.CaseNotes.AddAsync(entity);
            await _context.SaveChangesAsync();
            return MapToDto(entity);
        }

        public async Task<caseNoteDTO?> UpdateAsync(caseNoteDTO dto)
        {
            var existing = await _context.CaseNotes.FirstOrDefaultAsync(n => n.Id == dto.Id);
            if (existing == null) return null;

            existing.CaseId = dto.CaseId;
            existing.Date = dto.Date;
            existing.Notes = dto.Notes;
            existing.UpdatedBy = dto.UpdatedBy;
            existing.UpdatedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return MapToDto(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.CaseNotes.FirstOrDefaultAsync(n => n.Id == id);
            if (existing == null) return false;
            _context.CaseNotes.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
