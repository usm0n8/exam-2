using Domain.Entities;

namespace Infrastructure.Services;

public class ProductService
{
    List<Product> products = [];
    private int cnt = 0;

    public void AddProduct(Product product)
    {
        if(product.Name == " " || product.Name == "" || product.Name == null)
        {
            Console.WriteLine("Enter name of your product!");
            return;
        }
        if(product.Price < 0)
        {
            Console.WriteLine("Price must be 0 or greater than 0!");
            return;
        }
        if(product.Quantity < 0)
        {
            Console.WriteLine("Quantity must be 0 or greater than 0!");
            return;
        }
        else
        {
            cnt++;
            product.ID = cnt;
            products.Add(product);
        }
    }

    public List<Product> GetAll()
    {
        return products;
    }

    public void UpdateProduct(Product product)
    {
        foreach (var item in products)
        {
            if(item.ID == product.ID)
            {
                item.Name = product.Name;
                item.Price = product.Price;
                item.Quantity = product.Quantity;
                return;
            }
        }
    }

    public void DeleteProduct(int id)
    {
        foreach (var item in products)
        {
            if(item.ID == id)
            {
                products.Remove(item);
                return;
            }
        }
    }

    public void IncreaseStock(int amount, int id)
    {
        foreach (var item in products)
        {
            if(item.ID == id)
            {
                item.Quantity += amount;
                return;
            }
        }
    }

    public void DecreaseStock(int amount, int id)
    {
        foreach (var item in products)
        {
            if(item.ID == id)
            {
                if(item.Quantity < amount)
                {
                    Console.WriteLine("Error! Your amount is greater than quntity!");
                    return;
                }
                else
                {
                    item.Quantity -= amount;
                    return;
                }
            }
        }
    }
}
