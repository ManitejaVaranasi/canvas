using System.ComponentModel.DataAnnotations;

namespace StockAnalysis.API.Models
{
    public class Stock
    {
        public int Id { get; set; }
        
        [Required]
        [MaxLength(10)]
        public string Ticker { get; set; } = string.Empty;
        
        [Required]
        public DateTime Date { get; set; }
        
        [Required]
        public decimal Open { get; set; }
        
        [Required]
        public decimal High { get; set; }
        
        [Required]
        public decimal Low { get; set; }
        
        [Required]
        public decimal Close { get; set; }
        
        [Required]
        public long Volume { get; set; }
        
        // Calculated fields
        public decimal DailyChange => Close - Open;
        public decimal DailyChangePercent => Open != 0 ? ((Close - Open) / Open) * 100 : 0;
    }

    public class StockDto
    {
        public int Id { get; set; }
        public string? Ticker { get; set; }
        public DateTime Date { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public long Volume { get; set; }
        public decimal DailyChange { get; set; }
        public decimal DailyChangePercent { get; set; }
    }

    public class StockImportDto
    {
        public string? Ticker { get; set; }
        public DateTime Date { get; set; }
        public decimal Open { get; set; }
        public decimal High { get; set; }
        public decimal Low { get; set; }
        public decimal Close { get; set; }
        public long Volume { get; set; }
    }

    public class StockStatistics
    {
        public string? Ticker { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal StartPrice { get; set; }
        public decimal EndPrice { get; set; }
        public decimal HighestPrice { get; set; }
        public decimal LowestPrice { get; set; }
        public decimal AverageVolume { get; set; }
        public decimal TotalVolume { get; set; }
        public decimal PercentageChange { get; set; }
    }
}