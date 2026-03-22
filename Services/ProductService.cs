using RestApiBoilerplate.DTOs;
using RestApiBoilerplate.Models;
using RestApiBoilerplate.Repositories;

namespace RestApiBoilerplate.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _repo;
    public ProductService(IProductRepository repo) => _repo = repo;

    public async Task<IEnumerable<ProductResponseDto>> GetAllAsync() =>
        (await _repo.GetAllAsync()).Select(ToDto);

    public async Task<ProductResponseDto?> GetByIdAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        return p is null ? null : ToDto(p);
    }

    public async Task<ProductResponseDto> CreateAsync(ProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock
        };
        return ToDto(await _repo.CreateAsync(product));
    }

    public async Task<ProductResponseDto?> UpdateAsync(int id, ProductDto dto)
    {
        var updated = new Product
        {
            Name = dto.Name,
            Description = dto.Description,
            Price = dto.Price,
            Stock = dto.Stock
        };
        var result = await _repo.UpdateAsync(id, updated);
        return result is null ? null : ToDto(result);
    }

    public async Task<bool> DeleteAsync(int id) => await _repo.DeleteAsync(id);

    private static ProductResponseDto ToDto(Product p) =>
        new(p.Id, p.Name, p.Description, p.Price, p.Stock);
}