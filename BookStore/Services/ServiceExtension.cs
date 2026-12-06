using BookStore.Services.AuthorServices;
using BookStore.Services.BookServices;

namespace BookStore.Services
{
    public static class ServiceExtension
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IBookService, BookService>();
            return services;
        }
    }
}
