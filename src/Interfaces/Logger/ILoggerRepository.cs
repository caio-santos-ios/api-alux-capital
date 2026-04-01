using api_alux_capital.src.Models;
using api_alux_capital.src.Models.Base;
using api_alux_capital.src.Shared.DTOs;
using api_alux_capital.src.Shared.Utils;

namespace api_alux_capital.src.Interfaces
{
    public interface ILoggerRepository
    {
        Task<ResponseApi<List<dynamic>>> GetAllAsync(PaginationUtil<Logger> pagination);
        Task<ResponseApi<dynamic?>> GetByIdAggregateAsync(string id);
        Task<ResponseApi<Logger?>> GetByIdAsync(string id);
        Task<int> GetCountDocumentsAsync(PaginationUtil<Logger> pagination);
        Task<ResponseApi<Logger?>> CreateAsync(Logger logger);
        Task<ResponseApi<Logger?>> UpdateAsync(Logger logger);
        Task<ResponseApi<Logger>> DeleteAsync(DeleteDTO request);
    }
}
