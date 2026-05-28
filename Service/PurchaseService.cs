using SupermarketDebtAPI.DTOs;
using SupermarketDebtAPI.Mappings;
using SupermarketDebtAPI.Models;
using SupermarketDebtAPI.Repositories;
using SupermarketDebtAPI.ViewModels;

namespace SupermarketDebtAPI.Service
{
    public class PurchaseService : BaseService<Purchase>
    {
        private readonly IPurchaseRepository _purchaseRepo;
        private readonly IProductRepository _productRepo;
        private readonly ICustomerRepository _customerRepo;

        public PurchaseService(IPurchaseRepository purchaseRepo, IProductRepository productRepo, ICustomerRepository customerRepo)
            : base(purchaseRepo)
        {
            _purchaseRepo = purchaseRepo;
            _productRepo = productRepo;
            _customerRepo = customerRepo;
        }

        // ✅ إضافة مشتريات متعددة (منتج واحد أو أكثر)
        public CustomerPurchasesViewModel? CreateBulkPurchases(BulkPurchaseDto dto)
        {
            var customer = _customerRepo.GetById(dto.CustomerId);
            if (customer == null) return null;

            var purchaseVMs = new List<PurchaseViewModel>();
            decimal totalNewDebt = 0; // نجمع كل المشتريات الجديدة

            foreach (var purchaseDto in dto.Purchases)
            {
                var product = _productRepo.GetById(purchaseDto.ProductId);
                if (product == null) continue;

                var total = product.Price * purchaseDto.Quantity;
                totalNewDebt += total; // نجمع السعر الكلي لكل عملية شراء

                var purchase = new Purchase
                {
                    CustomerId = dto.CustomerId,
                    ProductId = purchaseDto.ProductId,
                    Quantity = purchaseDto.Quantity,
                    TotalPrice = total,
                    Date = DateTime.Now
                };

                _purchaseRepo.Add(purchase);

                purchaseVMs.Add(PurchaseMapping.ToViewModel(purchase, product));
            }

            // تحديث الدين مرة وحدة بعد جمع كل المشتريات
            customer.Debt += totalNewDebt;
            _customerRepo.Update(customer);

            return new CustomerPurchasesViewModel
            {
                CustomerName = customer.Name,
                Debt = customer.Debt, // الدين النهائي بعد التحديث
                Purchases = purchaseVMs
            };
        }


        // جلب المشتريات حسب الزبون (قائمة فقط)
        public IEnumerable<PurchaseViewModel> GetPurchasesByCustomer(int customerId)
        {
            var purchases = _purchaseRepo.GetPurchasesByCustomer(customerId);

            var result = new List<PurchaseViewModel>();
            foreach (var purchase in purchases)
            {
                var product = _productRepo.GetById(purchase.ProductId);
                if (product != null)
                {
                    result.Add(PurchaseMapping.ToViewModel(purchase, product));
                }
            }
            return result;
        }

        // جلب الزبون مع مشترياته (الشكل الجديد)
        public CustomerPurchasesViewModel? GetCustomerWithPurchases(int customerId)
        {
            var customer = _customerRepo.GetById(customerId);
            if (customer == null) return null;

            var purchases = _purchaseRepo.GetPurchasesByCustomer(customerId);

            return CustomerPurchasesMapping.ToViewModel(customer, purchases, _productRepo);
        }
    }
}









//using SupermarketDebtAPI.DTOs;
//using SupermarketDebtAPI.Mappings;
//using SupermarketDebtAPI.Models;
//using SupermarketDebtAPI.Repositories;
//using SupermarketDebtAPI.ViewModels;

//namespace SupermarketDebtAPI.Service
//{
//    public class PurchaseService : BaseService<Purchase>
//    {
//        private readonly IPurchaseRepository _purchaseRepo;
//        private readonly IProductRepository _productRepo;
//        private readonly ICustomerRepository _customerRepo;

//        public PurchaseService(IPurchaseRepository purchaseRepo, IProductRepository productRepo, ICustomerRepository customerRepo)
//            : base(purchaseRepo)
//        {
//            _purchaseRepo = purchaseRepo;
//            _productRepo = productRepo;
//            _customerRepo = customerRepo;
//        }

//        // إضافة عملية شراء جديدة
//        public PurchaseViewModel? CreatePurchase(PurchaseDto dto)
//        {
//            var product = _productRepo.GetById(dto.ProductId);
//            if (product == null) return null;

//            var total = product.Price * dto.Quantity;

//            var purchase = new Purchase
//            {
//                CustomerId = dto.CustomerId,
//                ProductId = dto.ProductId,
//                Quantity = dto.Quantity,
//                TotalPrice = total,
//                Date = DateTime.Now
//            };

//            _purchaseRepo.Add(purchase);

//            return PurchaseMapping.ToViewModel(purchase, product);
//        }

//        // جلب المشتريات حسب الزبون
//        public IEnumerable<PurchaseViewModel> GetPurchasesByCustomer(int customerId)
//        {
//            var purchases = _purchaseRepo.GetPurchasesByCustomer(customerId);

//            // لازم نجيب المنتجات المرتبطة حتى نعرض الاسم والسعر
//            var result = new List<PurchaseViewModel>();
//            foreach (var purchase in purchases)
//            {
//                var product = _productRepo.GetById(purchase.ProductId);
//                if (product != null)
//                {
//                    result.Add(PurchaseMapping.ToViewModel(purchase, product));
//                }
//            }
//            return result;
//        }


//        // جلب الزبون مع مشترياته (الشكل الجديد)
//        public CustomerPurchasesViewModel? GetCustomerWithPurchases(int customerId)
//        {
//            var customer = _customerRepo.GetById(customerId);
//            if (customer == null) return null;

//            var purchases = _purchaseRepo.GetPurchasesByCustomer(customerId);

//            // نستفاد من المابر الجديد بدل الكود اليدوي
//            return CustomerPurchasesMapping.ToViewModel(customer, purchases, _productRepo);
//        }



//    }


//}
