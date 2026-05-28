namespace SupermarketDebtAPI.Service
{
    using SupermarketDebtAPI.Repositories;

    public class BaseService<T> where T : class
    {
        private readonly IGenericRepository<T> _repository;

        public BaseService(IGenericRepository<T> repository)
        {
            _repository = repository;
        }

        public T GetById(int id) => _repository.GetById(id);

        public IEnumerable<T> GetAll() => _repository.GetAll();

        public void Add(T entity) => _repository.Add(entity);

        public void Update(T entity) => _repository.Update(entity);

        public void Delete(int id) => _repository.Delete(id);
    }

}
