using Domain.Entities;
using Infrastructure.Services;

Product product1 = new Product()
{
    ID = 1,
    Name = "MacBook",
    Quantity = 10,
    Price = 12000
};

Product product2 = new Product()
{
    ID = 1,
    Name = "Dall",
    Quantity = 10,
    Price = 12000
};

Product product3 = new Product()
{
    ID = 1,
    Name = "Mouse",
    Quantity = 10,
    Price = 12000
};

Product product4 = new Product()
{
    ID = 1,
    Name = "iphone",
    Quantity = 1,
    Price = 12000
};

Product product5 = new Product()
{
    ID = 1,
    Name = "ball",
    Quantity = 10,
    Price = 1
};

ProductService productService = new ProductService();

productService.AddProduct(product1);
productService.AddProduct(product2);
productService.AddProduct(product3);
productService.AddProduct(product4);
productService.AddProduct(product5);
// var b = productService.GetAll();
// foreach (var item in b)
// {
//     System.Console.WriteLine($"{item.ID} {item.Name} {item.Price} {item.Quantity}");
// }

Product productUpdate = new Product()
{
    ID = 3,
    Name = "KeyBoard",
    Quantity = 10,
    Price = 150
};

Product productUpdate1 = new Product()
{
    ID = 4,
    Name = "iphone",
    Quantity = 234,
    Price = 12000
};

Product productUpdate2 = new Product()
{
    ID = 5,
    Name = "Ball",
    Quantity = 10,
    Price = 129
};

productService.UpdateProduct(productUpdate);
productService.UpdateProduct(productUpdate1);
productService.UpdateProduct(productUpdate2);

productService.DeleteProduct(5);
var a = productService.GetAll();
foreach (var item in a)
{
    Console.WriteLine($"{item.ID} {item.Name} {item.Price} {item.Quantity}");
}

Supplier supplier1 = new Supplier()
{
    ID = 2,
    Name = "Usmon",
    Email = "dcbsdbcsiucbds",
    Phone = "100998877"
};

Supplier supplier2 = new Supplier()
{
    ID = 2,
    Name = "fwefwef",
    Email = "dcbsdbcsiucbds",
    Phone = "100998877"
};

Supplier supplier3 = new Supplier()
{
    ID = 2,
    Name = "Forqon",
    Email = "fwefwe",
    Phone = "100998877"
};

Supplier supplier4 = new Supplier()
{
    ID = 2,
    Name = "Forqon",
    Email = "fwefwef",
    Phone = "100998877"
};

Supplier supplierUpdate = new Supplier()
{
    ID = 2,
    Name = "Ardasher",
    Email = "HelloWorld@gmail",
    Phone = "918888889"
};

Supplier supplierUpdate1 = new Supplier()
{
    ID = 3,
    Name = "Forqon",
    Email = "Furqon@gmail.com",
    Phone = "919922000"
};

Supplier supplierUpdate2 = new Supplier()
{
    ID = 4,
    Name = "Forqon",
    Email = "HellHello@gamil",
    Phone = "918878229"
};

SupplierService supplierService = new SupplierService();
supplierService.Create(supplier1);
supplierService.Create(supplier2);
supplierService.Create(supplier3);
supplierService.Create(supplier4);

supplierService.UpdateSupplier(supplierUpdate);
supplierService.UpdateSupplier(supplierUpdate1);
supplierService.UpdateSupplier(supplierUpdate2);

supplierService.DeleteSupplier(4);
var b = supplierService.GetAll();
foreach (var item in b)
{
    Console.WriteLine($"{item.ID} {item.Name} {item.Phone} {item.Email}");
}

