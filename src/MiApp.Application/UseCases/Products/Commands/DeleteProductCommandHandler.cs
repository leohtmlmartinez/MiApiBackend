using MiApp.Application.Interfaces;

namespace MiApp.Application.UseCases.Products.Commands;

public class DeleteProductCommandHandler
{
    private readonly IProductRepository _productRepository;

    public DeleteProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> HandleAsync(DeleteProductCommand command)
    {
        var product = await _productRepository.GetByIdAsync(command.Id);

        if (product == null)
        {
            return false;
        }

        await _productRepository.DeleteAsync(product);
        return true;
    }
}
