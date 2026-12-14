using Core.Abstractions;
using Core.Domain;
using Core.Events;

namespace Core.Services;

public sealed class CatalogService(ICatalogStore store)
{
    private readonly ICatalogStore _store = store ?? throw new ArgumentNullException(nameof(store));

    // 1. ОГОЛОШЕННЯ ПОДІЇ
    // Зовнішній код може тільки підписатися (+=) або відписатися (-=)
    public event EventHandler<CatalogChangedEventArgs>? Changed;

    // 2. ПРИВАТНИЙ МЕТОД ПІДНЯТТЯ ПОДІЇ
    // Викликається ТІЛЬКИ після успішної зміни стану
    private void OnChanged(Product p, CatalogChangeKind kind, int delta) => 
        Changed?.Invoke(this, new CatalogChangedEventArgs(p.Id, kind, delta, p.Quantity));

    public Product Add(string sku, string name, string unit, int quantity) 
    {
        var product = Product.Create(Guid.NewGuid().ToString("N")[..8], sku, name, unit, quantity);
        _store.Add(product);
        
        // Піднімаємо подію після успішного додавання
        OnChanged(product, CatalogChangeKind.Added, quantity); 
        return product; 
    } 

    public void Receive(string id, int quantity) 
    { 
        var product = _store.GetById(id) ?? throw new InvalidOperationException($"Немає запису з id={id}.");
        product.RegisterArrival(quantity); // Якщо тут буде виняток (напр. quantity < 0), подія НЕ підніметься!
        _store.Update(product);
        
        // Піднімаємо подію після успішного приходу
        OnChanged(product, CatalogChangeKind.Received, quantity); 
    }

    // НОВИЙ МЕТОД: Пошук за довільним критерієм через делегат Func
    public IReadOnlyList<Product> FindAll(Func<Product, bool> predicate) => 
        _store.List().Where(predicate).ToList();

    public IReadOnlyList<Product> All() => _store.List();
    public Product? Find(string id) => _store.GetById(id);
}