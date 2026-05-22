using MiApp.Application.DTOs;
using MiApp.Application.Interfaces;

namespace MiApp.Application.UseCases.Products.Queries;

public class GetProductByIdQueryHandler
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdQueryHandler(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<ProductDto?> HandleAsync(GetProductByIdQuery query)
    {
        var product = await _productRepository.GetByIdAsync(query.Id);

        if (product == null)
        {
            return null;
        }

        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock
        };
    }
}
