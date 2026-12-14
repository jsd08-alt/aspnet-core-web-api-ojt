
using api.Data;
using api.Mappers;
using api.Model;
using api.Dtos.Stock;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public StockController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Stock
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stocks = await _context.Stocks
                .ToListAsync();

            var stockDtos = stocks
                .Select(stock => stock.ToStockDto());

            return Ok(stockDtos);
        }

        // GET: api/Stock/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.Id == id);

            if (stock == null)
            {
                return NotFound();
            }

            return Ok(stock.ToStockDto());
        }

        // POST: api/Stock
        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateStockRequestDto stockDto
        )
        {
            var stock = stockDto.ToStockModel();

            await _context.Stocks.AddAsync(stock);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetById),
                new { id = stock.Id },
                stock.ToStockDto()
            );
        }

        // PUT: api/Stock/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateStockRequestDto stockDto
        )
        {
            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.Id == id);

            if (stock == null)
            {
                return NotFound();
            }

            stockDto.UpdateStockModel(stock);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Stock/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(
            [FromRoute] int id
        )
        {
            var stock = await _context.Stocks
                .FirstOrDefaultAsync(s => s.Id == id);

            if (stock == null)
            {
                return NotFound();
            }

            _context.Stocks.Remove(stock);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
