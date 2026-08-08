using System.Threading.Tasks;
using Lawyer.Service.Interfaces;
using Lawyer.Repository.Interfaces;
using Lawyer.Web.Models.dto;

namespace Lawyer.Service.Implementations
{
    public class LawyerInfoService : ILawyerInfoService
    {
        private readonly ILawyerInfoRepository _repo;
        public LawyerInfoService(ILawyerInfoRepository repo)
        {
            _repo = repo;
        }

        public Task<PagedResult<lawyerInfoDTO>> GetAllAsync(int pageNumber = 1, int pageSize = 10)
            => _repo.GetAllAsync(pageNumber, pageSize);

        public Task<lawyerInfoDTO?> GetByIdAsync(int id)
            => _repo.GetByIdAsync(id);

        public Task<lawyerInfoDTO> CreateAsync(lawyerInfoDTO dto)
            => _repo.AddAsync(dto);

        public Task<lawyerInfoDTO?> UpdateAsync(lawyerInfoDTO dto)
            => _repo.UpdateAsync(dto);

        public Task<bool> DeleteAsync(int id)
            => _repo.DeleteAsync(id);

        public Task<PagedResult<lawyerInfoDTO>> SearchByNameAsync(string name, int pageNumber = 1, int pageSize = 10)
            => _repo.SearchByNameAsync(name, pageNumber, pageSize);

        public Task<PagedResult<userDTO>> GetPendingAsync(int pageNumber = 1, int pageSize = 10)
            => _repo.GetPendingAsync(pageNumber, pageSize);

        public Task<lawyerInfoDTO?> ApproveAsync(int userId)
            => _repo.ApproveAsync(userId);
    }
}
