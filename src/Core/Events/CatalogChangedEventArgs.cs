namespace Core.Events;

// Дані події. Успадковуємо від EventArgs (стандарт .NET)
public sealed class CatalogChangedEventArgs(
    string id, 
    CatalogChangeKind kind, 
    int delta, 
    int quantityAfter) : EventArgs 
{ 
    // Властивості лише для читання з ініціалізаторами
    public string Id { get; } = id;
    public CatalogChangeKind Kind { get; } = kind;
    public int Delta { get; } = delta; // На скільки змінилась кількість (+ або -)
    public int QuantityAfter { get; } = quantityAfter; // Скільки стало після зміни
    
    // Час події не входить у конструктор, він задається автоматично
    public DateTimeOffset At { get; } = DateTimeOffset.Now; 
}