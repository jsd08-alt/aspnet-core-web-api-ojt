
using api.Data;
using api.Helpers;
using api.Interface;
using api.Model;
using Microsoft.EntityFrameworkCore;

namespace api.Repository
{
    public class StockRepository : IStockRepository
    {
        private readonly ApplicationDbContext _context;

        public StockRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET ALL
        public async Task<List<Stock>> GetAllAsync(QueryObject query)
        {
            var stocks = _context.Stocks
                .Include(s => s.Comments)
                .ThenInclude(a => a.AppUser)
                .AsQueryable();

            // FILTERING
            if (!string.IsNullOrWhiteSpace(query.Symbol))
            {
                stocks = stocks.Where(s =>
                    s.Symbol.Contains(query.Symbol));
            }

            if (!string.IsNullOrWhiteSpace(query.CompanyName))
            {
                stocks = stocks.Where(s =>
                    s.CompanyName.Contains(query.CompanyName));
            }

            // SORTING
            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals(
                    "Symbol",
                    StringComparison.OrdinalIgnoreCase))
                {
                    stocks = query.IsDescending
                        ? stocks.OrderByDescending(s => s.Symbol)
                        : stocks.OrderBy(s => s.Symbol);
                }
            }

            // PAGINATION
            var skipNumber = (query.PageNumber - 1) * query.PageSize;

            return await stocks
                .Skip(skipNumber)
                .Take(query.PageSize)
                .ToListAsync();
        }

        // GET BY ID
        public async Task<Stock?> GetByIdAsync(int id)
        {
            return await _context.Stocks
                .Include(s => s.Comments)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // GET BY SYMBOL
        public async Task<Stock?> GetBySymbolAsync(string symbol)
        {
            return await _context.Stocks
                .FirstOrDefaultAsync(s => s.Symbol == symbol);
        }

        // CREATE
        public async Task<Stock> CreateAsync(Stock stock)
        {
            await _context.Stocks.AddAsync(stock);
            await _context.SaveChangesAsync();

            return stock;
        }

        // UPDATE
        public async Task<Stock> UpdateAsync(Stock stock)
        {
            await _context.SaveChangesAsync();

            return stock;
        }

        // DELETE
        public async Task<Stock?> DeleteAsync(int id)
        {
            var stock = await GetByIdAsync(id);

            if (stock == null)
            {
                return null;
            }

            _context.Stocks.Remove(stock);
            await _context.SaveChangesAsync();

            return stock;
        }

        // CHECK IF STOCK EXISTS
        public async Task<bool> StockExistsAsync(int id)
        {
            return await _context.Stocks
                .AnyAsync(s => s.Id == id);
        }
    }
}
