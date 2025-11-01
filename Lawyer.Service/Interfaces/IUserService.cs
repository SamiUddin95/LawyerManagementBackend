using System;
using System.Threading.Tasks;
using Lawyer.Web.Models.dto;

namespace Lawyer.Service.Interfaces
{
    public interface IUserService
    {
        Task<PagedResult<userDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<userDTO?> GetByIdAsync(int id);
        Task<userDTO> CreateAsync(userDTO user, string password);
        Task<userDTO?> UpdateAsync(userDTO user);
        Task<bool> DeleteAsync(int id);
        Task<userDTO?> ValidateCredentialsAsync(string loginName, string password);
        Task<bool> UpdateNameAndPasswordAsync(int id, string name, string password);
    }
}
