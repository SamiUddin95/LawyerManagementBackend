using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Lawyer.Repository.Entities;
using Lawyer.Repository.Entities.Data;
using Lawyer.Repository.Interfaces;
using Lawyer.Web.Models.dto;

namespace Lawyer.Repository.Implementations
{
    public class LawyerInfoRepository : ILawyerInfoRepository
    {
        private readonly AppDbContext _context;
        public LawyerInfoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<lawyerInfoDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            var query = _context.LawyerInfos.AsNoTracking();
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(l => l.LastName).ThenBy(l => l.FirstName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new lawyerInfoDTO
                {
                    Id = l.Id,
                    FirstName = l.FirstName,
                    LastName = l.LastName,
                    Category = l.Category,
                    Phone = l.Phone,
                    Email = l.Email,
                    Biography = l.Biography,
                    Description = l.Description,
                    Rating = l.Rating,
                    Reviews = l.Reviews,
                    ProfilePhoto = l.ProfilePhoto,
                    IsActive = l.IsActive,
                    CreatedBy = l.CreatedBy,
                    CreatedOn = l.CreatedOn,
                    UpdatedBy = l.UpdatedBy,
                    UpdatedOn = l.UpdatedOn
                })
                .ToListAsync();

            return new PagedResult<lawyerInfoDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<lawyerInfoDTO?> GetByIdAsync(int id)
        {
            return await _context.LawyerInfos.AsNoTracking()
                .Where(l => l.Id == id)
                .Select(l => new lawyerInfoDTO
                {
                    Id = l.Id,
                    FirstName = l.FirstName,
                    LastName = l.LastName,
                    Category = l.Category,
                    Phone = l.Phone,
                    Email = l.Email,
                    Biography = l.Biography,
                    Description = l.Description,
                    Rating = l.Rating,
                    Reviews = l.Reviews,
                    ProfilePhoto = l.ProfilePhoto,
                    IsActive = l.IsActive,
                    CreatedBy = l.CreatedBy,
                    CreatedOn = l.CreatedOn,
                    UpdatedBy = l.UpdatedBy,
                    UpdatedOn = l.UpdatedOn
                })
                .FirstOrDefaultAsync();
        }

        public async Task<lawyerInfoDTO> AddAsync(lawyerInfoDTO dto)
        {
            var entity = new LawyerInfo
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Category = dto.Category,
                Phone = dto.Phone,
                Email = dto.Email,
                Biography = dto.Biography,
                Description = dto.Description,
                Rating = dto.Rating,
                Reviews = dto.Reviews,
                ProfilePhoto = dto.ProfilePhoto,
                IsActive = true,
                CreatedBy = dto.CreatedBy ?? "system",
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = dto.UpdatedBy ?? "system",
                UpdatedOn = DateTime.UtcNow
            };
            await _context.LawyerInfos.AddAsync(entity);
            await _context.SaveChangesAsync();

            dto.Id = entity.Id;
            dto.IsActive = entity.IsActive;
            dto.CreatedBy = entity.CreatedBy;
            dto.CreatedOn = entity.CreatedOn;
            dto.UpdatedBy = entity.UpdatedBy;
            dto.UpdatedOn = entity.UpdatedOn;
            return dto;
        }

        public async Task<lawyerInfoDTO?> UpdateAsync(lawyerInfoDTO dto)
        {
            var existing = await _context.LawyerInfos.FirstOrDefaultAsync(l => l.Id == dto.Id);
            if (existing == null) return null;

            existing.FirstName = dto.FirstName;
            existing.LastName = dto.LastName;
            existing.Category = dto.Category;
            existing.Phone = dto.Phone;
            existing.Email = dto.Email;
            existing.Biography = dto.Biography;
            existing.Description = dto.Description;
            existing.Rating = dto.Rating;
            existing.Reviews = dto.Reviews;
            existing.ProfilePhoto = dto.ProfilePhoto;
            existing.IsActive = dto.IsActive;
            existing.UpdatedBy = dto.UpdatedBy;
            existing.UpdatedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new lawyerInfoDTO
            {
                Id = existing.Id,
                FirstName = existing.FirstName,
                LastName = existing.LastName,
                Category = existing.Category,
                Phone = existing.Phone,
                Email = existing.Email,
                Biography = existing.Biography,
                Description = existing.Description,
                Rating = existing.Rating,
                Reviews = existing.Reviews,
                ProfilePhoto = existing.ProfilePhoto,
                IsActive = existing.IsActive,
                CreatedBy = existing.CreatedBy,
                CreatedOn = existing.CreatedOn,
                UpdatedBy = existing.UpdatedBy,
                UpdatedOn = existing.UpdatedOn
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.LawyerInfos.FirstOrDefaultAsync(l => l.Id == id);
            if (existing == null) return false;
            _context.LawyerInfos.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PagedResult<lawyerInfoDTO>> SearchByNameAsync(string name, int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            var term = (name ?? string.Empty).Trim().ToLower();
            var query = _context.LawyerInfos.AsNoTracking()
                .Where(l =>
                    (l.FirstName != null && l.FirstName.ToLower().Contains(term)) ||
                    (l.LastName != null && l.LastName.ToLower().Contains(term)) ||
                    ((l.FirstName + " " + l.LastName).ToLower().Contains(term))
                );

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(l => l.LastName).ThenBy(l => l.FirstName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(l => new lawyerInfoDTO
                {
                    Id = l.Id,
                    FirstName = l.FirstName,
                    LastName = l.LastName,
                    Category = l.Category,
                    Phone = l.Phone,
                    Email = l.Email,
                    Biography = l.Biography,
                    Description = l.Description,
                    Rating = l.Rating,
                    Reviews = l.Reviews,
                    ProfilePhoto = l.ProfilePhoto,
                    IsActive = l.IsActive,
                    CreatedBy = l.CreatedBy,
                    CreatedOn = l.CreatedOn,
                    UpdatedBy = l.UpdatedBy,
                    UpdatedOn = l.UpdatedOn
                })
                .ToListAsync();

            return new PagedResult<lawyerInfoDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}
