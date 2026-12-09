// Файл Order.cs (рівень 2)
namespace Shop;

internal class Order
{
    private int itemsCount;
    private decimal total;

    // Оформлення замовлення списує товар зі складу
    public void Add(Product product, int quantity)
    {
        //  5. Чому після невдалого додавання замовлення не змінилося, хоча в Order.Add немає try / catch?
        decimal sum = product.Sell(quantity);
        this.itemsCount += quantity;
        this.total += sum;
    }

    public decimal GetTotal() => this.total;

    public void PrintInfo() => Console.WriteLine($"У замовленні {this.itemsCount} шт. на {this.total} грн");
}
