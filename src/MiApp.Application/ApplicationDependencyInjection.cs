using Microsoft.Extensions.DependencyInjection;
using MiApp.Application.UseCases.Auth;
using MiApp.Application.UseCases.Products.Commands;
using MiApp.Application.UseCases.Products.Queries;
using MiApp.Application.UseCases.Users;

namespace MiApp.Application;

public static class ApplicationDependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<GetUsersUseCase>();
        services.AddScoped<GetUserByIdUseCase>();
        services.AddScoped<CreateUserUseCase>();
        services.AddScoped<UpdateUserUseCase>();
        services.AddScoped<DeleteUserUseCase>();

        services.AddScoped<GetProductsQueryHandler>();
        services.AddScoped<GetProductByIdQueryHandler>();
        services.AddScoped<CreateProductCommandHandler>();
        services.AddScoped<UpdateProductCommandHandler>();
        services.AddScoped<DeleteProductCommandHandler>();

        services.AddScoped<LoginUseCase>();

        return services;
    }
}
