using api_alux_capital.src.Models;
using api_alux_capital.src.Models.Base;
using api_alux_capital.src.Shared.DTOs;
using api_alux_capital.src.Shared.Utils;

namespace api_alux_capital.src.Interfaces
{
public interface IProfileUserRepository
{
    Task<ResponseApi<List<dynamic>>> GetAllAsync(PaginationUtil<ProfileUser> pagination);
    Task<ResponseApi<dynamic?>> GetByIdAggregateAsync(string id);
    Task<ResponseApi<ProfileUser?>> GetByIdAsync(string id);
    Task<ResponseApi<List<dynamic>>> GetSelectAsync(PaginationUtil<ProfileUser> pagination);
    Task<int> GetCountDocumentsAsync(PaginationUtil<ProfileUser> pagination);
    Task<ResponseApi<ProfileUser?>> CreateAsync(ProfileUser address);
    Task<ResponseApi<ProfileUser?>> UpdateAsync(ProfileUser address);
    Task<ResponseApi<ProfileUser>> DeleteAsync(DeleteDTO request);
}
}
