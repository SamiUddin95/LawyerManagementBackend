using System.Threading.Tasks;
using Lawyer.Repository.Interfaces;
using Lawyer.Service.Interfaces;
using Lawyer.Web.Models.dto;

namespace Lawyer.Service.Implementations
{
    public class CaseInfoService : ICaseInfoService
    {
        private readonly ICaseInfoRepository _repo;
        public CaseInfoService(ICaseInfoRepository repo)
        {
            _repo = repo;
        }

        public Task<PagedResult<caseInfoDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
            => _repo.GetAllAsync(pageNumber, pageSize);

        public Task<caseInfoDTO?> GetByIdAsync(int id)
            => _repo.GetByIdAsync(id);

        public Task<caseInfoListDTO?> GetByIdWithDetailsAsync(int id)
            => _repo.GetByIdWithDetailsAsync(id);

        public Task<PagedResult<caseInfoDTO>> GetByUserIdAsync(int userId, int pageNumber = 1, int pageSize = 10)
            => _repo.GetByUserIdAsync(userId, pageNumber, pageSize);

        public Task<PagedResult<caseInfoDTO>> GetByLawyerIdAsync(int lawyerId, int pageNumber = 1, int pageSize = 10)
            => _repo.GetByLawyerIdAsync(lawyerId, pageNumber, pageSize);

        public Task<PagedResult<caseInfoListDTO>> GetAllWithDetailsAsync(int pageNumber = 1, int pageSize = 10)
            => _repo.GetAllWithDetailsAsync(pageNumber, pageSize);

        public Task<caseInfoDTO> CreateAsync(caseInfoDTO dto)
            => _repo.AddAsync(dto);

        public Task<caseInfoDTO?> UpdateAsync(caseInfoDTO dto)
            => _repo.UpdateAsync(dto);

        public Task<bool> DeleteAsync(int id)
            => _repo.DeleteAsync(id);

        public async Task<(caseInfoDTO CaseInfo, System.Collections.Generic.List<caseNoteDTO> CaseNotes)> ScrapeCaseDetailsAsync(int districtId, string caseNo, string caseYear, string? caseDescription = null)
        {
            return await _repo.ScrapeCaseDetailsAsync(districtId, caseNo, caseYear, caseDescription);
        }
    }
}
