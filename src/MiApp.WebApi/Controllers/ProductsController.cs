using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiApp.Application.DTOs;
using MiApp.Application.UseCases.Products.Commands;
using MiApp.Application.UseCases.Products.Queries;
using MiApp.Domain.Exceptions;

namespace MiApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly GetProductsQueryHandler _getProductsQueryHandler;
    private readonly GetProductByIdQueryHandler _getProductByIdQueryHandler;
    private readonly CreateProductCommandHandler _createProductCommandHandler;
    private readonly UpdateProductCommandHandler _updateProductCommandHandler;
    private readonly DeleteProductCommandHandler _deleteProductCommandHandler;

    public ProductsController(
        GetProductsQueryHandler getProductsQueryHandler,
        GetProductByIdQueryHandler getProductByIdQueryHandler,
        CreateProductCommandHandler createProductCommandHandler,
        UpdateProductCommandHandler updateProductCommandHandler,
        DeleteProductCommandHandler deleteProductCommandHandler)
    {
        _getProductsQueryHandler = getProductsQueryHandler;
        _getProductByIdQueryHandler = getProductByIdQueryHandler;
        _createProductCommandHandler = createProductCommandHandler;
        _updateProductCommandHandler = updateProductCommandHandler;
        _deleteProductCommandHandler = deleteProductCommandHandler;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _getProductsQueryHandler.HandleAsync(new GetProductsQuery()));
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _getProductByIdQueryHandler.HandleAsync(new GetProductByIdQuery(id));

        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateProductRequest request)
    {
        try
        {
            var command = new CreateProductCommand(request.Name, request.Price, request.Stock);
            var product = await _createProductCommandHandler.HandleAsync(command);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateProductRequest request)
    {
        try
        {
            var command = new UpdateProductCommand(id, request.Name, request.Price, request.Stock);
            var updated = await _updateProductCommandHandler.HandleAsync(command);

            if (!updated)
            {
                return NotFound();
            }

            return NoContent();
        }
        catch (DomainException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _deleteProductCommandHandler.HandleAsync(new DeleteProductCommand(id));

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
