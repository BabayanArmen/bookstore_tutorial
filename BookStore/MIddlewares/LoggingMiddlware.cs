namespace BookStore.MIddlewares
{
    public class LoggingMiddlware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggingMiddlware> _logger;

        public LoggingMiddlware(
            RequestDelegate next, 
            ILogger<LoggingMiddlware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Console.WriteLine("Before : ", context);
            await _next(context);
            Console.WriteLine("After : ", context);
        }
    }
}
