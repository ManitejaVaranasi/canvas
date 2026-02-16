using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;
using StockAnalysis.API.Models;

namespace StockAnalysis.API.Services
{
    public interface ICsvDataService
    {
        Task<List<Stock>> LoadStocksAsync(string? ticker = null, DateTime? startDate = null, DateTime? endDate = null);
        Task<Stock?> GetStockByIdAsync(int id);
        Task<Stock> SaveStockAsync(Stock stock);
        Task<int> SaveStocksAsync(IEnumerable<Stock> stocks);
        Task<bool> DeleteStockAsync(int id);
        Task<List<string>> GetTickersAsync();
        string GetDataPath();
    }

    public class CsvDataService : ICsvDataService
    {
        private readonly ILogger<CsvDataService> _logger;
        private readonly string _dataPath;
        private readonly object _fileLock = new object();
        private int _nextId = 1;

        public CsvDataService(ILogger<CsvDataService> logger, IWebHostEnvironment env)
        {
            _logger = logger;
            _dataPath = Path.Combine(env.ContentRootPath, "Data", "stocks.csv");
            
            // Ensure directory exists
            var directory = Path.GetDirectoryName(_dataPath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }
            
            // Initialize next ID
            InitializeNextId();
        }

        public string GetDataPath() => _dataPath;

        private void InitializeNextId()
        {
            if (File.Exists(_dataPath))
            {
                try
                {
                    var stocks = LoadAllStocksInternal();
                    if (stocks.Any())
                    {
                        _nextId = stocks.Max(s => s.Id) + 1;
                    }
                }
                catch
                {
                    _nextId = 1;
                }
            }
        }

        public async Task<List<Stock>> LoadStocksAsync(string? ticker = null, DateTime? startDate = null, DateTime? endDate = null)
        {
            return await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var stocks = LoadAllStocksInternal();
                    
                    if (!string.IsNullOrEmpty(ticker))
                        stocks = stocks.Where(s => s.Ticker.Equals(ticker, StringComparison.OrdinalIgnoreCase)).ToList();
                    
                    if (startDate.HasValue)
                        stocks = stocks.Where(s => s.Date >= startDate.Value).ToList();
                    
                    if (endDate.HasValue)
                        stocks = stocks.Where(s => s.Date <= endDate.Value).ToList();
                    
                    return stocks.OrderBy(s => s.Date).ToList();
                }
            });
        }

        public async Task<Stock?> GetStockByIdAsync(int id)
        {
            var stocks = await LoadStocksAsync();
            return stocks.FirstOrDefault(s => s.Id == id);
        }

        public async Task<Stock> SaveStockAsync(Stock stock)
        {
            return await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var stocks = LoadAllStocksInternal();
                    
                    if (stock.Id == 0)
                    {
                        stock.Id = _nextId++;
                        stock.Ticker = stock.Ticker.ToUpper();
                        stocks.Add(stock);
                    }
                    else
                    {
                        var existingIndex = stocks.FindIndex(s => s.Id == stock.Id);
                        if (existingIndex >= 0)
                        {
                            stock.Ticker = stock.Ticker.ToUpper();
                            stocks[existingIndex] = stock;
                        }
                        else
                        {
                            throw new InvalidOperationException($"Stock with ID {stock.Id} not found");
                        }
                    }
                    
                    SaveAllStocksInternal(stocks);
                    return stock;
                }
            });
        }

        public async Task<int> SaveStocksAsync(IEnumerable<Stock> newStocks)
        {
            return await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var stocks = LoadAllStocksInternal();
                    var count = 0;
                    
                    foreach (var stock in newStocks)
                    {
                        stock.Id = _nextId++;
                        stock.Ticker = stock.Ticker.ToUpper();
                        stocks.Add(stock);
                        count++;
                    }
                    
                    SaveAllStocksInternal(stocks);
                    return count;
                }
            });
        }

        public async Task<bool> DeleteStockAsync(int id)
        {
            return await Task.Run(() =>
            {
                lock (_fileLock)
                {
                    var stocks = LoadAllStocksInternal();
                    var removed = stocks.RemoveAll(s => s.Id == id);
                    
                    if (removed > 0)
                    {
                        SaveAllStocksInternal(stocks);
                        return true;
                    }
                    
                    return false;
                }
            });
        }

        public async Task<List<string>> GetTickersAsync()
        {
            var stocks = await LoadStocksAsync();
            return stocks.Select(s => s.Ticker)
                        .Distinct()
                        .OrderBy(t => t)
                        .ToList();
        }

        private List<Stock> LoadAllStocksInternal()
        {
            if (!File.Exists(_dataPath))
            {
                return new List<Stock>();
            }

            try
            {
                using var reader = new StreamReader(_dataPath);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture));
                return csv.GetRecords<Stock>().ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading stocks from CSV");
                return new List<Stock>();
            }
        }

        private void SaveAllStocksInternal(List<Stock> stocks)
        {
            try
            {
                using var writer = new StreamWriter(_dataPath);
                using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture));
                csv.WriteRecords(stocks);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving stocks to CSV");
                throw;
            }
        }
    }
}