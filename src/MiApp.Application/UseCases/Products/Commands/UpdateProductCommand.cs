namespace MiApp.Application.UseCases.Products.Commands;

public sealed record UpdateProductCommand(int Id, string Name, decimal Price, int Stock);
