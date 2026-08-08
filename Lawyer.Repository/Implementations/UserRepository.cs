using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Lawyer.Repository.Entities;
using Lawyer.Repository.Entities.Data;
using Lawyer.Repository.Interfaces;
using Lawyer.Web.Models.dto;

namespace Lawyer.Repository.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<PagedResult<userDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
        {
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1) pageSize = 10;

            var query = _context.Users.AsNoTracking();

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(u => u.FullName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new userDTO
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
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

        public async Task<userDTO?> GetByIdAsync(int id)
        {
            return await _context.Users.AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new userDTO
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Phone = u.Phone,
                    IsActive = u.IsActive,
                    CreatedBy = u.CreatedBy,
                    CreatedOn = u.CreatedOn,
                    UpdatedBy = u.UpdatedBy,
                    UpdatedOn = u.UpdatedOn,
                    Password = u.PasswordHash,
                    Address = u.Address,
                    City = u.City,
                    ProfilePhoto = u.ProfilePhoto,
                    UserType = u.UserType
                }).FirstOrDefaultAsync();
        }

        public async Task<userDTO> AddAsync(userDTO dto, string passwordHash)
        {
            // Duplicate LoginName Validation (case-insensitive, trimmed)
            var email = dto.Email?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(email))
            {
                if (await _context.Users.AnyAsync(u => u.Email != null && u.Email.ToLower() == email.ToLower()))
                {
                    throw new ArgumentException("User already exists.");
                }
            }
            var entity = new User
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Phone = dto.Phone,
                PasswordHash = passwordHash,
                Address = dto.Address,
                City = dto.City,
                ProfilePhoto = dto.ProfilePhoto,
                UserType = dto.UserType,
                IsActive = dto.IsActive,
                CreatedBy = dto.CreatedBy ?? "system",
                CreatedOn = DateTime.UtcNow,
                UpdatedBy = dto.UpdatedBy ?? "system",
                UpdatedOn = DateTime.UtcNow
            };
            await _context.Users.AddAsync(entity);
            await _context.SaveChangesAsync();

            return new userDTO
            {
                Id = entity.Id,
                FullName = entity.FullName,
                Email = entity.Email,
                Phone = entity.Phone,
                Address = entity.Address,
                City = entity.City,
                ProfilePhoto = entity.ProfilePhoto,
                UserType = entity.UserType,
                IsActive = entity.IsActive,
                CreatedBy = entity.CreatedBy,
                CreatedOn = entity.CreatedOn,
                UpdatedBy = entity.UpdatedBy,
                UpdatedOn = entity.UpdatedOn
            };
        }

        public async Task<userDTO?> UpdateAsync(userDTO dto)
        {
            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Id == dto.Id);
            if (existing == null) return null;

            // Duplicate LoginName Validation (case-insensitive, trimmed) excluding self
            var email = dto.Email?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(email))
            {
                if (await _context.Users.AnyAsync(u => u.Id != dto.Id && u.Email != null && u.Email.ToLower() == email.ToLower()))
                {
                    throw new ArgumentException("Login name already exists.");
                }
            }

            existing.FullName = dto.FullName;
            existing.Email = dto.Email;
            existing.Phone = dto.Phone;
            existing.Address = dto.Address;
            existing.City = dto.City;
            existing.ProfilePhoto = dto.ProfilePhoto;
            existing.UserType = dto.UserType;
            existing.IsActive = dto.IsActive;
            existing.UpdatedBy = dto.UpdatedBy;
            existing.UpdatedOn = DateTime.UtcNow;
            

            await _context.SaveChangesAsync();

            return new userDTO
            {
                Id = existing.Id,
                FullName = existing.FullName,
                Email = existing.Email,
                Phone = existing.Phone,
                Address = existing.Address,
                City = existing.City,
                ProfilePhoto = existing.ProfilePhoto,
                UserType = existing.UserType,
                IsActive = existing.IsActive,
                CreatedBy = existing.CreatedBy,
                CreatedOn = existing.CreatedOn,
                UpdatedBy = existing.UpdatedBy,
                UpdatedOn = existing.UpdatedOn
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (existing == null) return false;
            _context.Users.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<(int Id, string PasswordHash, bool IsActive)?> GetAuthByLoginAsync(string email)
        {   
            var normalized = (email ?? string.Empty).Trim().ToLower();
            var data = await _context.Users.AsNoTracking()
                .Where(u => u.Email != null && u.Email.ToLower() == normalized)
                .Select(u => new { u.Id, u.PasswordHash, u.IsActive })
                .FirstOrDefaultAsync();
            if (data == null) return null;
            return (data.Id, data.PasswordHash!, data.IsActive);
        }


        public async Task<bool> UpdateNameAndPasswordAsync(int id, string name, string passwordHash)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            if (user == null) return false;
            if (!string.IsNullOrWhiteSpace(name))
            {
                user.FullName = name;
            }
            user.PasswordHash = passwordHash;
            user.UpdatedOn = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
