using GalleryDataAccess.Interfaces;
using GalleryDataAccess.Services;
using Microsoft.Extensions.DependencyInjection;

namespace GalleryDataAccess;

public static class DependencyInjection
{
    public static IServiceCollection AddGalleryDataAccess(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IBorrowService, BorrowService>();
        return services;
    }
}
