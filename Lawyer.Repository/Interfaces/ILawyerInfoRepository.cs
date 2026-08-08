using System.Threading.Tasks;
using Lawyer.Web.Models.dto;

namespace Lawyer.Repository.Interfaces
{
    public interface ILawyerInfoRepository
    {
        Task<PagedResult<lawyerInfoDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<lawyerInfoDTO?> GetByIdAsync(int id);
        Task<lawyerInfoDTO> AddAsync(lawyerInfoDTO dto);
        Task<lawyerInfoDTO?> UpdateAsync(lawyerInfoDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<PagedResult<lawyerInfoDTO>> SearchByNameAsync(string name, int pageNumber = 1, int pageSize = 10);
        Task<PagedResult<userDTO>> GetPendingAsync(int pageNumber = 1, int pageSize = 10);
        Task<lawyerInfoDTO?> ApproveAsync(int userId);
    }
}
