using Core;
using Core.Abstractions;
using Core.Events;
using Core.Services;
using Core.Storage;

// ===== COMPOSITION ROOT (з тижня 5) =====
bool useFile = args.Contains("--file");
string dataPath = Path.Combine(AppContext.BaseDirectory, "data", "catalog.json");

ICatalogStore store = useFile
    ? new FileCatalogStore(dataPath)
    : new InMemoryCatalogStore(SampleData.Products());

var service = new CatalogService(store);
Console.WriteLine($"[Режим] Сховище: {store.GetType().Name}");
Console.WriteLine(new string('-', 40));

// ===== КРОК 3: ПІДПИСКА ЛОКАЛЬНИМ МЕТОДОМ =====
// Створюємо папку logs, якщо її немає
var logPath = Path.Combine(AppContext.BaseDirectory, "logs", "app.log");
Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

// Локальний метод — щоб потім можна було відписатися через -=
void OnCatalogChanged(object? sender, CatalogChangedEventArgs e)
{
    // Формат: HH:mm:ss | Kind (вирівняно) | Id | Delta (+/-) | залишок
    var line = $"{e.At:HH:mm:ss} {e.Kind,-8} {e.Id} {e.Delta,4:+0;-0} → залишок {e.QuantityAfter}";
    Console.WriteLine(line);
    File.AppendAllText(logPath, line + Environment.NewLine);
}

service.Changed += OnCatalogChanged; // Перший підписник

// ===== КРОК 4: ДРУГИЙ ПІДПИСНИК — ЛЯМБДА ІЗ ЗАМИКАННЯМ =====
int changes = 0;
service.Changed += (_, _) => changes++; // Замикання над змінною changes

// ===== КРОК 5: ОСНОВНИЙ СЦЕНАРІЙ =====
Console.WriteLine("\n=== Сценарій 1: успішні операції ===");
var created = service.Add("SKU-101", "Кабель UTP cat6", "м", 50);
service.Receive(created.Id, 25);
service.Receive(created.Id, 10);

Console.WriteLine($"\nПодій отримано: {changes}"); // Має бути 3

// ===== ВІДПИСКА =====
Console.WriteLine("\n=== Відписка OnCatalogChanged ===");
service.Changed -= OnCatalogChanged;

service.Receive(created.Id, 5); // Тиха операція: консоль мовчить, файл не росте
Console.WriteLine($"Подій отримано: {changes}"); // Має бути 4 (лише лямбда-лічильник)

// ===== КРОК 6: СЦЕНАРІЙ ВІДМОВИ =====
Console.WriteLine("\n=== Сценарій 2: порушення інваріанту ===");
try
{
    service.Receive(created.Id, -10); // Від'ємна кількість
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine($" [Очікувана помилка] {ex.Message}");
    Console.WriteLine($" Подій отримано: {changes} (має залишитись 4 — події НЕ БУЛО!)");
}

try
{
    service.Receive("NON-EXISTENT-ID", 10);
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($" [Очікувана помилка] {ex.Message}");
}

// ===== КРОК 7: FINDALL З FUNC =====
Console.WriteLine("\n=== Сценарій 3: пошук через Func (FindAll) ===");
Console.WriteLine("Товари з залишком < 100:");
var lowStock = service.FindAll(p => p.Quantity < 100);
foreach (var p in lowStock)
{
    Console.WriteLine($" {p.Id} {p.Sku,-10} {p.Name,-25} {p.Quantity,5} {p.Unit}");
}

Console.WriteLine("\nТовари з одиницею виміру 'м':");
var meters = service.FindAll(p => p.Unit == "м");
foreach (var p in meters)
{
    Console.WriteLine($" {p.Id} {p.Sku,-10} {p.Name,-25} {p.Quantity,5} {p.Unit}");
}