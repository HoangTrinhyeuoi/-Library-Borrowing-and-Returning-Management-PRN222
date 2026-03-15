using GalleryRepositories.Implementations;
using GalleryRepositories.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace GalleryRepositories;

public static class DependencyInjection
{
    public static IServiceCollection AddGalleryRepositories(this IServiceCollection services)
    {
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IBorrowRecordRepository, BorrowRecordRepository>();
        services.AddScoped<ISessionRepository, SessionRepository>();
        return services;
    }
}
