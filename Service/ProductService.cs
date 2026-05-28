using SupermarketDebtAPI.DTOs;
using SupermarketDebtAPI.Mappings;
using SupermarketDebtAPI.Models;
using SupermarketDebtAPI.Repositories;
using SupermarketDebtAPI.Service;
using SupermarketDebtAPI.ViewModels;

public class ProductService : BaseService<Product>
{
    private readonly IProductRepository _productRepo;

    public ProductService(IProductRepository productRepo) : base(productRepo)
    {
        _productRepo = productRepo;
    }

    public IEnumerable<ProductViewModel> GetAllProducts()
    {
        var products = _productRepo.GetAll();
        return products.Select(p => ProductMapping.ToViewModel(p));
    }

    public ProductViewModel? GetProductById(int id)
    {
        var product = _productRepo.GetById(id);
        if (product == null) return null;
        return ProductMapping.ToViewModel(product);
    }

    public ProductViewModel AddProduct(ProductDto dto)
    {
        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price
        };

        _productRepo.Add(product);
        return ProductMapping.ToViewModel(product);
    }

    public IEnumerable<ProductViewModel> GetCheapProducts(decimal maxPrice)
    {
        var products = _productRepo.GetProductsCheaperThan(maxPrice);
        return products.Select(p => ProductMapping.ToViewModel(p));
    }
}
