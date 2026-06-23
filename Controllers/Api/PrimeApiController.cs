using Microsoft.AspNetCore.Mvc;
using PreTest.Models;

namespace PreTest.Controllers.Api
{
    [Route("api/prime")]
    [ApiController]
    public class PrimeApiController : ControllerBase
    {
        [HttpGet("check/{numberString}")]
        public IActionResult CheckPrime(string numberString)
        {
            // 1. Length validation
            if (numberString.Length > 19)
            {
                return BadRequest(new { error = "Input is too long. Maximum allowed length is 19 digits." });
            }

            // 2. Input parsing
            if (!long.TryParse(numberString, out long number))
            {
                return BadRequest(new { error = "Invalid number format." });
            }

            // 3. Prevent server blocking: Set a 2-second execution timeout.
            using var cts = new CancellationTokenSource(2000); 

            try
            {
                bool isPrime = IsPrimeOptimized(number, cts.Token);
                
                var result = new PrimeResult 
                { 
                    Number = number, 
                    IsPrime = isPrime 
                };
                
                return Ok(result);
            }
            catch (OperationCanceledException)
            {
                return StatusCode(408, new { error = "Request Timeout: Processing time exceeded the 2-second limit." });
            }
        }

        // --- Algorithm: Optimized Trial Division---
        // This method is highly suitable and fastest for general web inputs.
        // 
        // Note for future scaling: 
        // If this API needs to support massive numbers we should consider switching to the Miller-Rabin
        private bool IsPrimeOptimized(long n, CancellationToken token)
        {
            if (n <= 1) return false;
            if (n <= 3) return true;
            
            if (n % 2 == 0 || n % 3 == 0) return false;

            long limit = (long)Math.Sqrt(n);

            for (long i = 5; i <= limit; i += 6)
            {
                token.ThrowIfCancellationRequested();

                if (n % i == 0 || n % (i + 2) == 0)
                    return false;
            }
            
            return true;
        }
    }
}
