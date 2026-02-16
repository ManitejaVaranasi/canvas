using Microsoft.AspNetCore.Mvc;
using StockAnalysis.API.Services;

namespace StockAnalysis.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnalysisController : ControllerBase
    {
        private readonly IAnalysisService _analysisService;
        private readonly ILogger<AnalysisController> _logger;

        public AnalysisController(IAnalysisService analysisService, ILogger<AnalysisController> logger)
        {
            _analysisService = analysisService;
            _logger = logger;
        }

        [HttpGet("yearly/{year}")]
        public async Task<ActionResult<YearlyAnalysis>> GetYearlyAnalysis(int year)
        {
            try
            {
                if (year < 1900 || year > DateTime.Now.Year)
                {
                    return BadRequest("Invalid year");
                }

                var analysis = await _analysisService.GetYearlyAnalysisAsync(year);
                return Ok(analysis);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving analysis for year {Year}", year);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("ticker/{ticker}/year/{year}")]
        public async Task<ActionResult<YearlyResult>> GetTickerYearlyResult(string ticker, int year)
        {
            try
            {
                if (year < 1900 || year > DateTime.Now.Year)
                {
                    return BadRequest("Invalid year");
                }

                var result = await _analysisService.GetTickerYearlyResultAsync(ticker, year);
                if (result == null)
                {
                    return NotFound($"No data found for ticker {ticker} in year {year}");
                }

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving result for ticker {Ticker} year {Year}", ticker, year);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("multi-year")]
        public async Task<ActionResult<List<YearlyAnalysis>>> GetMultiYearAnalysis(
            [FromQuery] int startYear = 2018,
            [FromQuery] int endYear = 2020)
        {
            try
            {
                if (startYear < 1900 || endYear > DateTime.Now.Year || startYear > endYear)
                {
                    return BadRequest("Invalid year range");
                }

                var analyses = await _analysisService.GetMultiYearAnalysisAsync(startYear, endYear);
                return Ok(analyses);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving multi-year analysis for {StartYear}-{EndYear}", startYear, endYear);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}