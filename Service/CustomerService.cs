using SupermarketDebtAPI.DTOs;
using SupermarketDebtAPI.Mappings;
using SupermarketDebtAPI.Models;
using SupermarketDebtAPI.Repositories;
using SupermarketDebtAPI.Service;
using SupermarketDebtAPI.ViewModels;

public class CustomerService : BaseService<Customer>
{
    private readonly ICustomerRepository _customerRepo;

    public CustomerService(ICustomerRepository customerRepo) : base(customerRepo)
    {
        _customerRepo = customerRepo;
    }

    // دالة عامة: كل الزبائن كـ ViewModel
    public IEnumerable<CustomerViewModel> GetAllCustomers()
    {
        var customers = _customerRepo.GetAll();
        return customers.Select(c => CustomerMapping.ToViewModel(c));
    }

    // دالة عامة: زبون واحد كـ ViewModel
    public CustomerViewModel? GetCustomerById(int id)
    {
        var customer = _customerRepo.GetById(id);
        if (customer == null) return null;
        return CustomerMapping.ToViewModel(customer);
    }

    // إضافة زبون جديد
    public CustomerViewModel AddCustomer(CustomerDto dto)
    {
        var customer = new Customer
        {
            Name = dto.Name,
            Debt = dto.Debt
        };

        _customerRepo.Add(customer);
        return CustomerMapping.ToViewModel(customer);
    }

    // زبائن حسب الدين
    public IEnumerable<CustomerViewModel> GetCustomersWithHighDebt(decimal threshold)
    {
        var customers = _customerRepo.GetCustomersWithDebtGreaterThan(threshold);
        return customers.Select(c => CustomerMapping.ToViewModel(c));
    }


}
