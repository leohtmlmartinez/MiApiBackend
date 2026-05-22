using MiApp.Application.Interfaces;

namespace MiApp.Application.UseCases.Products.Commands;

public class UpdateProductCommandHandler
{
    private readonly IProductRepository _productRepository;

    public UpdateProductCommandHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<bool> HandleAsync(UpdateProductCommand command)
    {
        var product = await _productRepository.GetByIdAsync(command.Id);

        if (product == null)
        {
            return false;
        }

        product.Update(command.Name, command.Price, command.Stock);
        await _productRepository.UpdateAsync(product);
        return true;
    }
}
