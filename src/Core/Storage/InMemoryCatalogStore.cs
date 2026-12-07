using Core.Abstractions;
using Core.Domain;

namespace Core.Storage;

// Первинний конструктор (C# 12): параметр seed одразу стає доступним у класі
public sealed class InMemoryCatalogStore(IEnumerable<Product>? seed = null) : ICatalogStore
{
    // Створюємо словник. Якщо seed == null, беремо порожній масив [].
    // StringComparer.OrdinalIgnoreCase означає, що "p-001" і "P-001" — це один і той самий ключ.
    private readonly Dictionary<string, Product> _items =
        (seed ?? []).ToDictionary(p => p.Id, StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Product> List() => _items.Values.ToList();

    public Product? GetById(string id) => _items.GetValueOrDefault(id);

    public void Add(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        if (_items.ContainsKey(item.Id))
            throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
        _items.Add(item.Id, item);
    }

    public void Update(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _items[item.Id] = item;
    }

    public bool Remove(string id) => _items.Remove(id);
}