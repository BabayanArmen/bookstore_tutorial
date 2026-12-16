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
            //Console.WriteLine("Before : ", context);

            var request = context.Request;

            Console.WriteLine("========== REQUEST ==========");
            Console.WriteLine($"Method: {request.Method}");
            Console.WriteLine($"URL: {request.Scheme}://{request.Host}{request.Path}{request.QueryString}");
            Console.WriteLine($"Protocol: {request.Protocol}");
            Console.WriteLine($"Content-Type: {request.ContentType}");
            Console.WriteLine($"IP: {context.Connection.RemoteIpAddress}");

            foreach (var header in request.Headers)
            {
                Console.WriteLine($"{header.Key}: {header.Value}");
            }

            await _next(context);
            Console.WriteLine("After : ", context);
        }
    }
}
