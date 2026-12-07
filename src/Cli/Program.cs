using Core;
using Core.Abstractions;
using Core.Services;
using Core.Storage;

// 1. COMPOSITION ROOT: Вирішуємо, яке сховище використовувати
bool useFile = args.Contains("--file");
string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "catalog.json");

ICatalogStore store = useFile 
    ? new FileCatalogStore(dataPath) 
    : new InMemoryCatalogStore(SampleData.Products());

// Створюємо сервіс. Він навіть не здогадується, яке саме сховище ми йому дали!
var service = new CatalogService(store);

Console.WriteLine($"[Режим] Сховище: {store.GetType().Name}");
Console.WriteLine(new string('-', 40));

// 2. СЦЕНАРІЙ 1: Успіх
try 
{
    Console.WriteLine("\n=== Сценарій 1: успіх ===");
    
    // Додаємо новий товар
    var product = service.Add("SKU-101", "Кабель UTP cat6", "м", 50);
    Console.WriteLine($"Створено: {product}");
    
    // Робимо прихід товару
    service.Receive(product.Id, 25);
    Console.WriteLine($"Після приходу (25): {service.Find(product.Id)}");
    
    // Виводимо весь каталог
    Console.WriteLine("\nВесь каталог:");
    foreach (var p in service.All())
    {
        Console.WriteLine($" {p.Id} {p.Sku,-10} {p.Name,-25} {p.Quantity,5} {p.Unit}");
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Помилка в сценарії 1: {ex.Message}");
}

// 3. СЦЕНАРІЙ 2: Порушення правил (Спроба отримати неіснуючий товар)
try
{
    Console.WriteLine("\n=== Сценарій 2: порушення правил ===");
    service.Receive("NON-EXISTENT-ID", 10);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($" [Очікувана помилка] {ex.Message}");
}