namespace StockAnalysis.API.Services
{
    public class YearlyResult
    {
        public string Ticker { get; set; } = string.Empty;
        public decimal YearlyChange { get; set; }
        public decimal PercentChange { get; set; }
        public decimal TotalVolume { get; set; }
    }

    public class YearlyAnalysis
    {
        public int Year { get; set; }
        public List<YearlyResult> Results { get; set; } = new();
        public YearlyResult? GreatestPercentIncrease { get; set; }
        public YearlyResult? GreatestPercentDecrease { get; set; }
        public YearlyResult? GreatestTotalVolume { get; set; }
    }

    public interface IAnalysisService
    {
        Task<YearlyAnalysis> GetYearlyAnalysisAsync(int year);
        Task<YearlyResult?> GetTickerYearlyResultAsync(string ticker, int year);
        Task<List<YearlyAnalysis>> GetMultiYearAnalysisAsync(int startYear, int endYear);
    }

    public class AnalysisService : IAnalysisService
    {
        private readonly ICsvDataService _csvDataService;
        private readonly ILogger<AnalysisService> _logger;

        public AnalysisService(ICsvDataService csvDataService, ILogger<AnalysisService> logger)
        {
            _csvDataService = csvDataService;
            _logger = logger;
        }

        public async Task<YearlyAnalysis> GetYearlyAnalysisAsync(int year)
        {
            var startDate = new DateTime(year, 1, 1);
            var endDate = new DateTime(year, 12, 31);

            var allStocks = await _csvDataService.LoadStocksAsync(null, startDate, endDate);
            var tickers = allStocks.Select(s => s.Ticker).Distinct().ToList();

            var results = new List<YearlyResult>();

            foreach (var ticker in tickers)
            {
                var yearlyResult = await CalculateYearlyResult(ticker, year);
                if (yearlyResult != null)
                {
                    results.Add(yearlyResult);
                }
            }

            var analysis = new YearlyAnalysis
            {
                Year = year,
                Results = results
            };

            if (results.Any())
            {
                analysis.GreatestPercentIncrease = results.OrderByDescending(r => r.PercentChange).First();
                analysis.GreatestPercentDecrease = results.OrderBy(r => r.PercentChange).First();
                analysis.GreatestTotalVolume = results.OrderByDescending(r => r.TotalVolume).First();
            }

            return analysis;
        }

        public async Task<YearlyResult?> GetTickerYearlyResultAsync(string ticker, int year)
        {
            return await CalculateYearlyResult(ticker.ToUpper(), year);
        }

        public async Task<List<YearlyAnalysis>> GetMultiYearAnalysisAsync(int startYear, int endYear)
        {
            var analyses = new List<YearlyAnalysis>();
            
            for (int year = startYear; year <= endYear; year++)
            {
                var analysis = await GetYearlyAnalysisAsync(year);
                analyses.Add(analysis);
            }

            return analyses;
        }

        private async Task<YearlyResult?> CalculateYearlyResult(string ticker, int year)
        {
            var startDate = new DateTime(year, 1, 1);
            var endDate = new DateTime(year, 12, 31);

            var stocks = await _csvDataService.LoadStocksAsync(ticker, startDate, endDate);
            
            if (!stocks.Any())
                return null;

            var orderedStocks = stocks.OrderBy(s => s.Date).ToList();
            var firstStock = orderedStocks.First();
            var lastStock = orderedStocks.Last();

            var openingPrice = firstStock.Open;
            var closingPrice = lastStock.Close;
            var yearlyChange = closingPrice - openingPrice;
            var percentChange = openingPrice != 0 ? (yearlyChange / openingPrice) * 100 : 0;
            var totalVolume = stocks.Sum(s => s.Volume);

            return new YearlyResult
            {
                Ticker = ticker,
                YearlyChange = yearlyChange,
                PercentChange = percentChange,
                TotalVolume = totalVolume
            };
        }
    }
}