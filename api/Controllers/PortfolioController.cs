
using api.Extensions;
using api.Interface;
using api.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers
{
    [Route("api/portfolio")]
    [ApiController]
    [Authorize]
    public class PortfolioController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly IStockRepository _stockRepository;
        private readonly IPortfolioRepository _portfolioRepository;

        public PortfolioController(
            UserManager<AppUser> userManager,
            IStockRepository stockRepository,
            IPortfolioRepository portfolioRepository)
        {
            _userManager = userManager;
            _stockRepository = stockRepository;
            _portfolioRepository = portfolioRepository;
        }

        // GET: api/portfolio
        [HttpGet]
        public async Task<IActionResult> GetUserPortfolio()
        {
            var username = User.GetUsername();

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized();
            }

            var appUser = await _userManager.FindByNameAsync(username);

            if (appUser == null)
            {
                return NotFound("User not found");
            }

            var userPortfolio =
                await _portfolioRepository.GetUserPortfolio(appUser);

            return Ok(userPortfolio);
        }

        // POST: api/portfolio?symbol=AAPL
        [HttpPost]
        public async Task<IActionResult> AddPortfolio(
            [FromQuery] string symbol)
        {
            if (string.IsNullOrWhiteSpace(symbol))
            {
                return BadRequest("Stock symbol is required");
            }

            var username = User.GetUsername();

            if (string.IsNullOrWhiteSpace(username))
            {
                return Unauthorized();
            }

            var appUser = await _userManager.FindByNameAsync(username);

            if (appUser == null)
            {
                return NotFound("User not found");
            }

            var stock = await _stockRepository.GetBySymbolAsync(symbol);

            if (stock == null)
            {
                return BadRequest("Stock not found");
            }

            var userPortfolio =
                await _portfolioRepository.GetUserPortfolio(appUser);

            if (userPortfolio.Any(e =>
                e.Symbol.Equals(
                    symbol,
                    StringComparison.OrdinalIgnoreCase)))
            {
                return BadRequest("Cannot add same stock to portfolio");
            }

            var portfolioModel = new Portfolio
            {
                StockId = stock.Id,
                AppUserId = appUser.Id
            };

            await _portfolioRepository.CreateAsync(portfolioModel);

            return Ok(portfolioModel);
        }

        [HttpDelete]
        [Authorize]
        public async Task<IActionResult> DeletePortfolio(string symbol)
        {
            var username = User.GetUsername();
            var appUser = await _userManager.FindByNameAsync(username);

            var userPortfolio = await _portfolioRepository.GetUserPortfolio(appUser);
            var filteredStock = userPortfolio
                .Where(s => s.Symbol.Equals(symbol, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (filteredStock.Count == 1)
            {
                await _portfolioRepository.DeletePortfolio(appUser, symbol);
            }
            else
            {
                return BadRequest("Stock not found in your portfolio");
            }

            return Ok();
        }
    }
}
