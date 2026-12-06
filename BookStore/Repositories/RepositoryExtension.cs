using BookStore.Repositories.AuthorRepository;
using BookStore.Repositories.BookRepository;

namespace BookStore.Repositories
{
    public static class RepositoryExtension
    {
        public static IServiceCollection RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<IAuthorRepo, AuthorRepo>();
            services.AddScoped<IBookRepo, BookRepo>();
            return services;
        }
    }
}
