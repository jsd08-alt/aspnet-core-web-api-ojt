
using api.Interface;
using api.Mappers;
using api.Dtos.Stock;
using Microsoft.AspNetCore.Mvc;
using api.Helpers;
using Microsoft.AspNetCore.Authorization;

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
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] QueryObject query)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var stocks = await _stockRepository.GetAllAsync(query);

            var stockDtos = stocks
                .Select(stock => stock.ToStockDto()).ToList();

            return Ok(stockDtos);
        }

        // GET: api/Stock/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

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
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var stock = stockDto.ToStockModel();

            await _stockRepository.CreateAsync(stock);

            return CreatedAtAction(
                nameof(GetById),
                new { id = stock.Id },
                stock.ToStockDto()
            );
        }

        // PUT: api/Stock/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateStockRequestDto stockDto
        )
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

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
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var stock = await _stockRepository.DeleteAsync(id);

            if (stock == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
