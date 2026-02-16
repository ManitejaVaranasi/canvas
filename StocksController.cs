using Microsoft.AspNetCore.Mvc;
using StockAnalysis.API.Models;
using StockAnalysis.API.Services;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace StockAnalysis.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StocksController : ControllerBase
    {
        private readonly IStockService _stockService;
        private readonly ILogger<StocksController> _logger;

        public StocksController(IStockService stockService, ILogger<StocksController> logger)
        {
            _stockService = stockService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<StockDto>>> GetStocks(
            [FromQuery] string? ticker = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null)
        {
            try
            {
                var stocks = await _stockService.GetStocksAsync(ticker, startDate, endDate);
                var stockDtos = stocks.Select(s => new StockDto
                {
                    Id = s.Id,
                    Ticker = s.Ticker,
                    Date = s.Date,
                    Open = s.Open,
                    High = s.High,
                    Low = s.Low,
                    Close = s.Close,
                    Volume = s.Volume,
                    DailyChange = s.DailyChange,
                    DailyChangePercent = s.DailyChangePercent
                });

                return Ok(stockDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stocks");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StockDto>> GetStock(int id)
        {
            try
            {
                var stock = await _stockService.GetStockAsync(id);
                if (stock == null)
                {
                    return NotFound();
                }

                var stockDto = new StockDto
                {
                    Id = stock.Id,
                    Ticker = stock.Ticker,
                    Date = stock.Date,
                    Open = stock.Open,
                    High = stock.High,
                    Low = stock.Low,
                    Close = stock.Close,
                    Volume = stock.Volume,
                    DailyChange = stock.DailyChange,
                    DailyChangePercent = stock.DailyChangePercent
                };

                return Ok(stockDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving stock {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("tickers")]
        public async Task<ActionResult<IEnumerable<string>>> GetTickers()
        {
            try
            {
                var tickers = await _stockService.GetTickersAsync();
                return Ok(tickers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tickers");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<StockDto>> CreateStock(StockImportDto stockDto)
        {
            try
            {
                var stock = new Stock
                {
                    Ticker = stockDto.Ticker ?? string.Empty,
                    Date = stockDto.Date,
                    Open = stockDto.Open,
                    High = stockDto.High,
                    Low = stockDto.Low,
                    Close = stockDto.Close,
                    Volume = stockDto.Volume
                };

                var createdStock = await _stockService.CreateStockAsync(stock);

                var resultDto = new StockDto
                {
                    Id = createdStock.Id,
                    Ticker = createdStock.Ticker,
                    Date = createdStock.Date,
                    Open = createdStock.Open,
                    High = createdStock.High,
                    Low = createdStock.Low,
                    Close = createdStock.Close,
                    Volume = createdStock.Volume,
                    DailyChange = createdStock.DailyChange,
                    DailyChangePercent = createdStock.DailyChangePercent
                };

                return CreatedAtAction(nameof(GetStock), new { id = createdStock.Id }, resultDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating stock");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("import")]
        public async Task<ActionResult> ImportStocks(List<StockImportDto> stockDtos)
        {
            try
            {
                var stocks = stockDtos.Select(dto => new Stock
                {
                    Ticker = dto.Ticker ?? string.Empty,
                    Date = dto.Date,
                    Open = dto.Open,
                    High = dto.High,
                    Low = dto.Low,
                    Close = dto.Close,
                    Volume = dto.Volume
                });

                var count = await _stockService.BulkImportAsync(stocks);
                return Ok(new { message = $"Successfully imported {count} stock records" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing stocks");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("import/csv")]
        public async Task<ActionResult> ImportFromCsv(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                return BadRequest("File is empty");
            }

            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HeaderValidated = null,
                    MissingFieldFound = null
                };

                using var reader = new StreamReader(file.OpenReadStream());
                using var csv = new CsvReader(reader, config);
                
                var records = csv.GetRecords<StockImportDto>().ToList();
                
                var stocks = records.Select(dto => new Stock
                {
                    Ticker = dto.Ticker ?? string.Empty,
                    Date = dto.Date,
                    Open = dto.Open,
                    High = dto.High,
                    Low = dto.Low,
                    Close = dto.Close,
                    Volume = dto.Volume
                });

                var count = await _stockService.BulkImportAsync(stocks);
                return Ok(new { message = $"Successfully imported {count} stock records from CSV" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error importing CSV");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{ticker}/statistics")]
        public async Task<ActionResult<StockStatistics>> GetStatistics(
            string ticker,
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate)
        {
            try
            {
                var statistics = await _stockService.GetStockStatisticsAsync(ticker, startDate, endDate);
                if (statistics == null)
                {
                    return NotFound($"No data found for ticker {ticker} between {startDate:yyyy-MM-dd} and {endDate:yyyy-MM-dd}");
                }

                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving statistics for {Ticker}", ticker);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}