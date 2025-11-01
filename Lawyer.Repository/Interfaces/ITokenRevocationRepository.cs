using System;
using System.Threading.Tasks;

namespace Lawyer.Repository.Interfaces
{
    public interface ITokenRevocationRepository
    {
        Task<bool> IsRevokedAsync(string jti);
        Task RevokeAsync(string jti, DateTime expiresAt);
    }
}
