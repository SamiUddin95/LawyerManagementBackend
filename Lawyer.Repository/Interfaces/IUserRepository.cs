using System;
using System.Threading.Tasks;
using Lawyer.Web.Models.dto;


namespace Lawyer.Repository.Interfaces
{
    public interface IUserRepository
    {
        Task<PagedResult<userDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<userDTO?> GetByIdAsync(int id);
        Task<userDTO> AddAsync(userDTO user, string passwordHash);
        Task<userDTO?> UpdateAsync(userDTO user);
        Task<bool> DeleteAsync(int id);
        Task<(int Id, string PasswordHash, bool IsActive)?> GetAuthByLoginAsync(string email);
        Task<bool> UpdateNameAndPasswordAsync(int id, string name, string passwordHash);
    }
}
