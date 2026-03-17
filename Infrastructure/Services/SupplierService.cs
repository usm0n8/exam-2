using Domain.Entities;

namespace Infrastructure.Services;

public class SupplierService
{
    List<Supplier> suppliers = [];
    private int cnt = 0;
    public void Create(Supplier supplier)
    {
        if(supplier.Name == " " || supplier.Name == "" || supplier.Name == null)
        {
            Console.WriteLine("You must enter your name!");
            return;
        }
        if(supplier.Phone == " " || supplier.Phone == "" || supplier.Phone == null || supplier.Phone.Length < 9 ||supplier.Phone.Length > 9)
        {
            Console.WriteLine("You must enter your phone number!");
            return;
        }
        if(supplier.Email == " " || supplier.Email == "" || supplier.Email == null)
        {
            Console.WriteLine("You must enter your Email!");
            return;
        }
        else
        {
            cnt++;
            supplier.ID = cnt;
            suppliers.Add(supplier);
        }
    }

    public List<Supplier> GetAll()
    {
        return suppliers;
    }

    public void UpdateSupplier(Supplier supplier)
    {
        foreach (var item in suppliers)
        {
            if(item.ID == supplier.ID)
            {
                item.Name = supplier.Name;
                item.Email = supplier.Email;
                item.Phone = supplier.Phone;
                return;
            }
        }
    }

    public void DeleteSupplier(int id)
    {
        foreach (var item in suppliers)
        {
            if(item.ID == id)
            {
                suppliers.Remove(item);
                return;
            }
        }
    }
}
