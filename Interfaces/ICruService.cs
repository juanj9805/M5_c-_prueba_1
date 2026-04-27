namespace test.Interfaces;

public interface ICruService<T> where T : class
{
    T Create(T entity);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> GetByIdAsync(int id);
    Task<T> UpdateAsync(T entity);
}