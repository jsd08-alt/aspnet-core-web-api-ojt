
using api.Data;
using api.Mappers;
using api.Model;
using api.Dtos.Stock;
using Microsoft.AspNetCore.Mvc;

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
        public IActionResult GetAll()
        {
            var stocks = _context.Stocks
                .ToList()
                .Select(stock => stock.ToStockDto());

            return Ok(stocks);
        }

        // GET: api/Stock/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var stock = _context.Stocks
                .FirstOrDefault(s => s.Id == id);

            if (stock == null)
            {
                return NotFound();
            }

            return Ok(stock.ToStockDto());
        }

        // POST: api/Stock
        [HttpPost]
        public IActionResult Create(
            [FromBody] CreateStockRequestDto stockDto
        )
        {
            var stock = stockDto.ToStockModel();

            _context.Stocks.Add(stock);
            _context.SaveChanges();

            return CreatedAtAction(
                nameof(GetById),
                new { id = stock.Id },
                stock.ToStockDto()
            );
        }

        // PUT: api/Stock/{id}
        [HttpPut("{id}")]
        public IActionResult Update(
            int id,
            [FromBody] UpdateStockRequestDto stockDto
        )
        {
            var stock = _context.Stocks
                .FirstOrDefault(s => s.Id == id);

            if (stock == null)
            {
                return NotFound();
            }

            stockDto.UpdateStockModel(stock);
            _context.SaveChanges();

            return NoContent();

        }

        [HttpDelete("{id}")]
        public IActionResult Delete([FromRoute]int id)
        {
            var stock = _context.Stocks
                .FirstOrDefault(s => s.Id == id);

            if (stock == null)
            {
                return NotFound();
            }

            _context.Stocks.Remove(stock);
            _context.SaveChanges();

            return NoContent();
        }


    }
}
