namespace Core.Events;

// Перелічення типу події
public enum CatalogChangeKind 
{ 
    Added,    // Додано новий товар
    Received, // Зроблено прихід
    Issued,   // Зроблено видачу
    Removed   // Видалено товар
}