namespace SupermarketDebtAPI.Mappings
{
    using SupermarketDebtAPI.Models;
    using SupermarketDebtAPI.DTOs;
    using SupermarketDebtAPI.ViewModels;

    public static class CustomerMapping
    {
        // Model → DTO
        public static CustomerDto ToDto(Customer customer)
        {
            return new CustomerDto
            {
                Name = customer.Name,
                Debt = customer.Debt
            };
        }

       
        // Model → ViewModel
        public static CustomerViewModel ToViewModel(Customer customer)
        {
            string status = customer.Debt == 0 ? "Paid" :
                            customer.Debt < 100 ? "Low" : "High";

            return new CustomerViewModel
            {
                Id = customer.Id,
                Name = customer.Name,
                Debt = customer.Debt,
                DebtStatus = status
            };
        }
    }
}
