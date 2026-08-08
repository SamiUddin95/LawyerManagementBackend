using System.Collections.Generic;
using System.Threading.Tasks;
using Lawyer.Web.Models.dto;

namespace Lawyer.Service.Interfaces
{
    public interface ICaseNoteService
    {
        Task<PagedResult<caseNoteDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10);
        Task<caseNoteDTO?> GetByIdAsync(int id);
        Task<PagedResult<caseNoteDTO>> GetByCaseIdAsync(string caseId, int pageNumber = 1, int pageSize = 10);
        Task<List<caseNoteDTO>> GetAllByCaseIdAsync(string caseId);
        Task<List<caseNoteDTO>> GetAllByCaseIdsAsync(List<string> caseIds);
        Task<caseNoteDTO> CreateAsync(caseNoteDTO dto);
        Task<caseNoteDTO?> UpdateAsync(caseNoteDTO dto);
        Task<bool> DeleteAsync(int id);
    }
}
