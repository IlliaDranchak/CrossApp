using Core.Abstractions;
using Core.Domain;

namespace Core.Services;

// Первинний конструктор: приймає інтерфейс сховища
public sealed class CatalogService(ICatalogStore store)
{
    // Зберігаємо залежність. ?? throw одразу кидає помилку, якщо передали null
    private readonly ICatalogStore _store = store ?? throw new ArgumentNullException(nameof(store));

    // Операція 1: Додати новий товар
    public Product Add(string sku, string name, string unit, int quantity)
    {
        // Генеруємо унікальний ID (перші 8 символів GUID)
        var id = Guid.NewGuid().ToString("N")[..8];
        
        // Створюємо сутність (інваріанти перевіряються всередині Create)
        var product = Product.Create(id, sku, name, unit, quantity);
        
        // Зберігаємо через інтерфейс
        _store.Add(product);
        return product;
    }

    // Операція 2: Прихід товару (RegisterArrival)
    public void Receive(string id, int quantity)
    {
        // Шукаємо товар. Якщо немає — ?? throw кидає помилку
        var product = _store.GetById(id) ?? throw new InvalidOperationException($"Немає запису з id={id}.");
        
        // Змінюємо стан сутності (інваріанти перевіряються всередині RegisterArrival)
        product.RegisterArrival(quantity);
        
        // Оновлюємо в сховищі
        _store.Update(product);
    }

    // Операція 3: Отримати всі товари
    public IReadOnlyList<Product> All() => _store.List();

    // Операція 4: Знайти за ID
    public Product? Find(string id) => _store.GetById(id);
}