using eCommerce.Application.Contracts;
using eCommerce.Domain;

namespace eCommerce.Application.Services;

public class ProductService
{
    private readonly ICommonRepository<Product>  _productsRepository;

    public ProductService(ICommonRepository<Product> productsRepository)
    {
        _productsRepository = productsRepository;
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        return await _productsRepository.GetAllAsync();
    }

    public async Task<Product> GetProductDetailsAsync(int productid)
    {
        return await _productsRepository.GetByIdAsync(productid);
    }
    
}