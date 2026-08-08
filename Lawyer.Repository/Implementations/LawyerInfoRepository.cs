using Lawyer.Repository.Entities;
using Lawyer.Repository.Entities.Data;
using Lawyer.Repository.Interfaces;
using Lawyer.Web.Models.dto;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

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
                .Select(l => MapToDto(l))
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
                .Select(l => MapToDto(l))
                .FirstOrDefaultAsync();
        }

        public async Task<lawyerInfoDTO> AddAsync(lawyerInfoDTO dto)
        {
            var entity = new LawyerInfo
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Phone = dto.Phone,
                Email = dto.Email,
                Biography = dto.Biography,
                Description = dto.Description,
                Rating = dto.Rating,
                Reviews = dto.Reviews,
                ProfilePhoto = dto.ProfilePhoto,
                IsActive = true,
                Active_Cases = dto.Active_Cases,
                Experience = dto.Experience,
                Expertise = dto.Expertise,
                Office_hours = dto.Office_hours,
                Status = dto.Status,
                Total_Cases = dto.Total_Cases,
                Win_Rate = dto.Win_Rate,
                UserId = dto.UserId,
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
            existing.Phone = dto.Phone;
            existing.Email = dto.Email;
            existing.Biography = dto.Biography;
            existing.Description = dto.Description;
            existing.Rating = dto.Rating;
            existing.Reviews = dto.Reviews;
            existing.ProfilePhoto = dto.ProfilePhoto;
            existing.IsActive = dto.IsActive;
            existing.Active_Cases = dto.Active_Cases;
            existing.Experience = dto.Experience;
            existing.Expertise = dto.Expertise;
            existing.Office_hours = dto.Office_hours;
            existing.Status = dto.Status;
            existing.Total_Cases = dto.Total_Cases;
            existing.Win_Rate = dto.Win_Rate;
            existing.UpdatedBy = dto.UpdatedBy;
            existing.UpdatedOn = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return new lawyerInfoDTO
            {
                Id = existing.Id,
                FirstName = existing.FirstName,
                LastName = existing.LastName,
                Phone = existing.Phone,
                Email = existing.Email,
                Biography = existing.Biography,
                Description = existing.Description,
                Rating = existing.Rating,
                Reviews = existing.Reviews,
                ProfilePhoto = existing.ProfilePhoto,
                IsActive = existing.IsActive,
                Active_Cases = dto.Active_Cases,
                Experience = dto.Experience,
                Expertise = dto.Expertise,
                Office_hours = dto.Office_hours,
                Status = dto.Status,
                Total_Cases = dto.Total_Cases,
                Win_Rate = dto.Win_Rate,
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
                .Select(l => MapToDto(l))
                .ToListAsync();

            return new PagedResult<lawyerInfoDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<PagedResult<userDTO>> GetPendingAsync(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;
            var query = _context.Users.AsNoTracking()
                .Where(u => u.UserType == "lawyer" && !u.IsActive);
            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(u => u.FullName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new userDTO
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Phone = u.Phone,
                    Email = u.Email,
                    Address = u.Address,
                    City = u.City,
                    ProfilePhoto = u.ProfilePhoto,
                    UserType = u.UserType,
                    IsActive = u.IsActive,
                    CreatedBy = u.CreatedBy,
                    CreatedOn = u.CreatedOn,
                    UpdatedBy = u.UpdatedBy,
                    UpdatedOn = u.UpdatedOn
                })
                .ToListAsync();

            return new PagedResult<userDTO>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<lawyerInfoDTO?> ApproveAsync(int userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
            if (user == null) return null;

            user.IsActive = true;
            user.UpdatedOn = DateTime.UtcNow;

            var lawyerInfo = new LawyerInfo
            {
                FirstName = user.FullName?.Split(' ')[0] ?? string.Empty,
                LastName = user.FullName?.Split(' ').Length > 1 ? string.Join(' ', user.FullName.Split(' ').Skip(1)) : string.Empty,
                Phone = user.Phone,
                Email = user.Email,
                IsActive = true,
                Status = "Approved",
                UserId = userId,
                CreatedBy = "admin",
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = "admin",
                UpdatedOn = DateTime.UtcNow
            };

            await _context.LawyerInfos.AddAsync(lawyerInfo);
            await _context.SaveChangesAsync();

            return MapToDto(lawyerInfo);
        }

        private static lawyerInfoDTO MapToDto(LawyerInfo l)
            => new()
            {
                Id = l.Id,
                FirstName = l.FirstName,
                LastName = l.LastName,
                Phone = l.Phone,
                Email = l.Email,
                Biography = l.Biography,
                Description = l.Description,
                Rating = l.Rating,
                Reviews = l.Reviews,
                ProfilePhoto = l.ProfilePhoto,
                IsActive = l.IsActive,
                Active_Cases = l.Active_Cases,
                Experience = l.Experience,
                Expertise = l.Expertise,
                Office_hours = l.Office_hours,
                Status = l.Status,
                Total_Cases = l.Total_Cases,
                Win_Rate = l.Win_Rate,
                UserId = l.UserId,
                CreatedBy = l.CreatedBy,
                CreatedOn = l.CreatedOn,
                UpdatedBy = l.UpdatedBy,
                UpdatedOn = l.UpdatedOn
            };
    }
}
