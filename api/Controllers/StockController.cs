
using api.Interface;
using api.Mappers;
using api.Dtos.Stock;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockController : ControllerBase
    {
        private readonly IStockRepository _stockRepository;

        public StockController(IStockRepository stockRepository)
        {
            _stockRepository = stockRepository;
        }

        // GET: api/Stock
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stocks = await _stockRepository.GetAllAsync();

            var stockDtos = stocks
                .Select(stock => stock.ToStockDto());

            return Ok(stockDtos);
        }

        // GET: api/Stock/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var stock = await _stockRepository.GetByIdAsync(id);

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

            await _stockRepository.CreateAsync(stock);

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
            var stock = await _stockRepository.GetByIdAsync(id);

            if (stock == null)
            {
                return NotFound();
            }

            stockDto.UpdateStockModel(stock);

            await _stockRepository.UpdateAsync(stock);

            return NoContent();
        }

        // DELETE: api/Stock/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var stock = await _stockRepository.DeleteAsync(id);

            if (stock == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
