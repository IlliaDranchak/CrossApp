using Core.Domain;

namespace Core.Abstractions;


public interface ICatalogStore
{
    // Отримати всі товари. 
    IReadOnlyList<Product> List();

    // Знайти товар за ID.
    Product? GetById(string id);

    // Додати новий товар.
    void Add(Product item);

    // Оновити існуючий товар 
    void Update(Product item);

    // Видалити товар. 
    bool Remove(string id);
}