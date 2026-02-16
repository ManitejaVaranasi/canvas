using Microsoft.EntityFrameworkCore;
using StockAnalysis.API.Models;
namespace StockAnalysis.API.Services
{
    public interface IStockService
    {
        Task<IEnumerable<Stock>> GetStocksAsync(string? ticker = null, DateTime? startDate = null, DateTime? endDate = null);
        Task<Stock?> GetStockAsync(int id);
        Task<Stock> CreateStockAsync(Stock stock);
        Task<Stock> UpdateStockAsync(Stock stock);
        Task<bool> DeleteStockAsync(int id);
        Task<IEnumerable<string>> GetTickersAsync();
        Task<int> BulkImportAsync(IEnumerable<Stock> stocks);
        Task<StockStatistics?> GetStockStatisticsAsync(string ticker, DateTime startDate, DateTime endDate);
    }
    
    public class StockService : IStockService
    {
        private readonly ICsvDataService _csvDataService;
        private readonly ILogger<StockService> _logger;
        
        public StockService(ICsvDataService csvDataService, ILogger<StockService> logger)
        {
            _csvDataService = csvDataService;
            _logger = logger;
        }
        
        public async Task<IEnumerable<Stock>> GetStocksAsync(string? ticker = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            return await _csvDataService.LoadStocksAsync(ticker, startDate, endDate);
        }
        public async Task<Stock?> GetStockAsync(int id)
        {
            return await _csvDataService.GetStockByIdAsync(id);
        }
        
        public async Task<Stock> CreateStockAsync(Stock stock)
        {
            return await _csvDataService.SaveStockAsync(stock);
        }
        
        public async Task<Stock> UpdateStockAsync(Stock stock)
        {
            return await _csvDataService.SaveStockAsync(stock);
        }
        
        public async Task<bool> DeleteStockAsync(int id)
        {
            return await _csvDataService.DeleteStockAsync(id);
        }
        public async Task<IEnumerable<string>> GetTickersAsync()
        {
            return await _csvDataService.GetTickersAsync();
        }
        
        public async Task<int> BulkImportAsync(IEnumerable<Stock> stocks)
        {
            return await _csvDataService.SaveStocksAsync(stocks);
        }
        
        public async Task<StockStatistics?> GetStockStatisticsAsync(string ticker, DateTime startDate, DateTime endDate)
        {
            var stocks = await _csvDataService.LoadStocksAsync(ticker.ToUpper(), startDate, endDate);
            if (!stocks.Any())
                return null;
            
            var orderedStocks = stocks.OrderBy(s => s.Date).ToList();
            var firstStock = orderedStocks.First();
            var lastStock = orderedStocks.Last();
            
            return new StockStatistics
            {
                Ticker = ticker.ToUpper(),
                StartDate = firstStock.Date,
                EndDate = lastStock.Date,
                StartPrice = firstStock.Open,
                EndPrice = lastStock.Close,
                HighestPrice = stocks.Max(s => s.High),
                LowestPrice = stocks.Min(s => s.Low),
                AverageVolume = (decimal)stocks.Average(s => s.Volume),
                TotalVolume = stocks.Sum(s => s.Volume),
                PercentageChange = firstStock.Open != 0 
                    ? ((lastStock.Close - firstStock.Open) / firstStock.Open) * 100 
                    : 0
            };
        }
    }
}