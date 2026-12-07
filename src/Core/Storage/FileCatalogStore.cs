using System.Text.Json;
using Core.Abstractions;
using Core.Domain;
using Core.Dto;

namespace Core.Storage;

// Первинний конструктор: шлях до файлу приходить сюди
public sealed class FileCatalogStore(string path) : ICatalogStore
{
    // Налаштування JSON: робимо файл красивим і читабельним (з відступами)
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    // Кеш у пам'яті (той самий словник, що й в InMemory)
    private readonly Dictionary<string, Product> _cache = new(StringComparer.OrdinalIgnoreCase);
    
    // Зберігаємо повний шлях до файлу
    private readonly string _path = Path.GetFullPath(path);
    
    // Прапорець: чи завантажили ми вже файл у пам'ять?
    private bool _loaded;

    // Приватний метод: завантажує файл у кеш ТІЛЬКИ один раз
    private void EnsureLoaded()
    {
        if (_loaded) return; // Якщо вже завантажено — виходимо

        if (File.Exists(_path))
        {
            // Читаємо файл, перетворюємо JSON на список DTO
            var json = File.ReadAllText(_path);
            var dtos = JsonSerializer.Deserialize<List<ProductDto>>(json) ?? [];
            
            // Перетворюємо кожне DTO на сутність Product через FromDto (інваріанти!)
            foreach (var dto in dtos)
            {
                var p = Product.FromDto(dto);
                _cache[p.Id] = p;
            }
        }
        _loaded = true;
    }

    // Приватний метод: записує кеш назад у файл
    private void Flush()
    {
        // Створюємо папку data, якщо її ще немає
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        
        // Перетворюємо сутності на DTO і зберігаємо в JSON
        var dtos = _cache.Values.Select(p => p.ToDto()).ToList();
        File.WriteAllText(_path, JsonSerializer.Serialize(dtos, Options));
    }

    public IReadOnlyList<Product> List()
    {
        EnsureLoaded();
        return _cache.Values.ToList();
    }

    public Product? GetById(string id)
    {
        EnsureLoaded();
        return _cache.GetValueOrDefault(id);
    }

    public void Add(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        EnsureLoaded();
        
        if (_cache.ContainsKey(item.Id))
            throw new InvalidOperationException($"Запис з id={item.Id} уже існує.");
            
        _cache.Add(item.Id, item);
        Flush(); // Зберігаємо зміни на диск
    }

    public void Update(Product item)
    {
        ArgumentNullException.ThrowIfNull(item);
        EnsureLoaded();
        
        _cache[item.Id] = item;
        Flush(); // Зберігаємо зміни на диск
    }

    public bool Remove(string id)
    {
        EnsureLoaded();
        
        if (!_cache.Remove(id)) return false;
        
        Flush(); // Зберігаємо зміни на диск
        return true;
    }
}