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
            ////Console.WriteLine("Before : ", context);

            //var request = context.Request;

            //Console.WriteLine("========== REQUEST ==========");
            //Console.WriteLine($"Method: {request.Method}");
            //Console.WriteLine($"URL: {request.Scheme}://{request.Host}{request.Path}{request.QueryString}");
            //Console.WriteLine($"Protocol: {request.Protocol}");
            //Console.WriteLine($"Content-Type: {request.ContentType}");
            //Console.WriteLine($"IP: {context.Connection.RemoteIpAddress}");

            //foreach (var header in request.Headers)
            //{
            //    Console.WriteLine($"{header.Key}: {header.Value}");
            //}

            //await _next(context);
            //Console.WriteLine("After : ", context);

            // Log Request
            context.Request.EnableBuffering();
            var requestBody = await new StreamReader(context.Request.Body).ReadToEndAsync();
            context.Request.Body.Position = 0;

            _logger.LogInformation("Incoming Request: {method} {url} \nBody: {body}",
                context.Request.Method, context.Request.Path, requestBody);

            // Capture Response
            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            await _next(context); // Call next middleware

            // Log Response
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
            context.Response.Body.Seek(0, SeekOrigin.Begin);

            _logger.LogInformation("Response: {statusCode}\nBody: {body}",
                context.Response.StatusCode, responseText);

            await responseBody.CopyToAsync(originalBodyStream);

        }
    }
}
