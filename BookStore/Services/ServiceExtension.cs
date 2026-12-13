using BookStore.Services.AuthorServices;
using BookStore.Services.BookServices;
using BookStore.Services.PublisherServices;

namespace BookStore.Services
{
    public static class ServiceExtension
    {
        public static IServiceCollection RegisterServices(this IServiceCollection services)
        {
            services.AddScoped<IAuthorService, AuthorService>();
            services.AddScoped<IBookService, BookService>();
            services.AddScoped<IPublisherService, PublisherService>();
            return services;
        }
    }
}
