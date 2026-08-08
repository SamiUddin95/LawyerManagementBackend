using System.Threading.Tasks;
using Lawyer.Web.Models.dto;

namespace Lawyer.Repository.Interfaces
{
    public interface ICaseInfoRepository
    {
        Task<PagedResult<caseInfoDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<caseInfoDTO?> GetByIdAsync(int id);
        Task<caseInfoListDTO?> GetByIdWithDetailsAsync(int id);
        Task<PagedResult<caseInfoDTO>> GetByUserIdAsync(int userId, int pageNumber = 1, int pageSize = 10);
        Task<PagedResult<caseInfoDTO>> GetByLawyerIdAsync(int lawyerId, int pageNumber = 1, int pageSize = 10);
        Task<PagedResult<caseInfoListDTO>> GetAllWithDetailsAsync(int pageNumber = 1, int pageSize = 10);
        Task<caseInfoDTO> AddAsync(caseInfoDTO dto);
        Task<caseInfoDTO?> UpdateAsync(caseInfoDTO dto);
        Task<bool> DeleteAsync(int id);
        Task<(caseInfoDTO CaseInfo, List<caseNoteDTO> CaseNotes)> ScrapeCaseDetailsAsync(int districtId, string caseNo, string caseYear, string? caseDescription = null);
    }
}
