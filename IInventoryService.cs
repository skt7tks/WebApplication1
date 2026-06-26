using Domain;

namespace Service;

public interface IInventoryService
{
    IEnumerable<Product> GetAll();
    Product? GetById(int id);
    Product Add(Product product);
    Product? Update(int id, Product product);
    bool Delete(int id);
    
    IEnumerable<Product> GetByPrice(Decimal price);
    IEnumerable<Product> GetBySupplier(int supplierId);
}