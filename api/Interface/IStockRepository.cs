
using api.Helpers;
using api.Model;

namespace api.Interface
{
    public interface IStockRepository
    {
        Task<List<Stock>> GetAllAsync(QueryObject query);

        Task<Stock?> GetByIdAsync(int id);

        Task<Stock?> GetBySymbolAsync(string symbol);

        Task<Stock> CreateAsync(Stock stock);

        Task<Stock> UpdateAsync(Stock stock);

        Task<Stock?> DeleteAsync(int id);

        Task<bool> StockExistsAsync(int id);
    }
}
