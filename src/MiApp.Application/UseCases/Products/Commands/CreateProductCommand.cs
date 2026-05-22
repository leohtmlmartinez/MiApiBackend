namespace MiApp.Application.UseCases.Products.Commands;

public sealed record CreateProductCommand(string Name, decimal Price, int Stock);
