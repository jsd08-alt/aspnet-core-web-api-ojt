
using api.Model;
using api.Dtos.Stock;
using api.Mappers;

namespace api.Mappers
{
    public static class StockMappers
    {
        // MODEL TO DTO
        public static StockDto ToStockDto(this Stock stockModel)
        {
            return new StockDto
            {
                Id = stockModel.Id,
                Symbol = stockModel.Symbol,
                CompanyName = stockModel.CompanyName,
                Purchase = stockModel.Purchase,
                LastDiv = stockModel.LastDiv,
                Industry = stockModel.Industry,
                MarketCap = stockModel.MarketCap,

                Comments = stockModel.Comments
                    .Select(c => c.ToCommentDto())
                    .ToList()
            };
        }

        // CREATE DTO TO MODEL
        public static Stock ToStockModel(this CreateStockRequestDto stockDto)
        {
            return new Stock
            {
                Symbol = stockDto.Symbol,
                CompanyName = stockDto.CompanyName,
                Purchase = stockDto.Purchase,
                LastDiv = stockDto.LastDiv,
                Industry = stockDto.Industry,
                MarketCap = stockDto.MarketCap
            };
        }

        // UPDATE DTO TO MODEL
        public static void UpdateStockModel(
            this UpdateStockRequestDto stockDto,
            Stock stockModel)
        {
            stockModel.Symbol = stockDto.Symbol;
            stockModel.CompanyName = stockDto.CompanyName;
            stockModel.Purchase = stockDto.Purchase;
            stockModel.LastDiv = stockDto.LastDiv;
            stockModel.Industry = stockDto.Industry;
            stockModel.MarketCap = stockDto.MarketCap;
        }
    }
}
