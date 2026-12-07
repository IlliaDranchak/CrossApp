using Core.Domain;

namespace Core;

public static class SampleData
{
    public static IEnumerable<Product> Products()
    {
        yield return Product.Create("P-001", "SKU-001", "Цемент М400 25кг", "шт", 100);
        yield return Product.Create("P-002", "SKU-002", "Пісок будівельний", "т", 50);
        yield return Product.Create("P-003", "SKU-003", "Цегла червона", "шт", 1000);
        yield return Product.Create("P-004", "SKU-004", "Фарба водоемульсійна 10л", "шт", 36);
        yield return Product.Create("P-005", "SKU-005", "Шпаклівка фінішна", "кг", 250);
        yield return Product.Create("P-006", "SKU-006", "Профіль CD-60", "м", 800);
        yield return Product.Create("P-007", "SKU-007", "Саморізи 3.5х25", "уп", 140);
        yield return Product.Create("P-008", "SKU-008", "Ґрунтовка глибокого проникнення", "л", 60);
        yield return Product.Create("P-009", "SKU-009", "Плитка керамічна", "м2", 310);
        yield return Product.Create("P-010", "SKU-010", "Клей плитковий", "кг", 540);
        yield return Product.Create("P-011", "SKU-011", "Гіпсокартон 12.5мм", "лист", 120);
        yield return Product.Create("P-012", "SKU-012", "Стрічка армуюча", "м", 500);
        yield return Product.Create("P-013", "SKU-013", "Ламінат 32 клас", "м2", 200);
        yield return Product.Create("P-014", "SKU-014", "Підкладка під ламінат", "м2", 250);
        yield return Product.Create("P-015", "SKU-015", "Плінтус ПВХ", "шт", 400);
        yield return Product.Create("P-016", "SKU-016", "Куточок алюмінієвий", "шт", 150);
    }
}