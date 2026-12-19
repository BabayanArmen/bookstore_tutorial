using BookStore.Repositories.AuthorPublisherRepository;
using BookStore.Repositories.AuthorRepository;
using BookStore.Repositories.BookRepository;
using BookStore.Repositories.PublisherRepository;

namespace BookStore.Repositories
{
    public static class RepositoryExtension
    {
        public static IServiceCollection RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<IAuthorRepo, AuthorRepo>();
            services.AddScoped<IBookRepo, BookRepo>();
            services.AddScoped<IPublisherRepo, PublisherRepo>();
            services.AddScoped<IAuthorPublisherRepo, AuthorPublisherRepo>();

            return services;
        }
    }
}
