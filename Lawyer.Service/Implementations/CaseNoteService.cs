using System.Collections.Generic;
using System.Threading.Tasks;
using Lawyer.Repository.Interfaces;
using Lawyer.Service.Interfaces;
using Lawyer.Web.Models.dto;

namespace Lawyer.Service.Implementations
{
    public class CaseNoteService : ICaseNoteService
    {
        private readonly ICaseNoteRepository _repo;
        public CaseNoteService(ICaseNoteRepository repo)
        {
            _repo = repo;
        }

        public Task<PagedResult<caseNoteDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
            => _repo.GetAllAsync(pageNumber, pageSize);

        public Task<caseNoteDTO?> GetByIdAsync(int id)
            => _repo.GetByIdAsync(id);

        public Task<PagedResult<caseNoteDTO>> GetByCaseIdAsync(string caseId, int pageNumber = 1, int pageSize = 10)
            => _repo.GetByCaseIdAsync(caseId, pageNumber, pageSize);

        public Task<List<caseNoteDTO>> GetAllByCaseIdAsync(string caseId)
            => _repo.GetAllByCaseIdAsync(caseId);

        public Task<List<caseNoteDTO>> GetAllByCaseIdsAsync(List<string> caseIds)
            => _repo.GetAllByCaseIdsAsync(caseIds);

        public Task<caseNoteDTO> CreateAsync(caseNoteDTO dto)
            => _repo.AddAsync(dto);

        public Task<caseNoteDTO?> UpdateAsync(caseNoteDTO dto)
            => _repo.UpdateAsync(dto);

        public Task<bool> DeleteAsync(int id)
            => _repo.DeleteAsync(id);
    }
}
