// Файл Product.cs (рівень 1)
namespace Shop;

internal class Product
{
    private string name;
    private decimal price;
    private int stock;

    public Product(string name, decimal price, int stock)
    {
        //  3. Навіщо перевіряти назву й ціну саме в конструкторі Product, а не в Program.cs перед створенням товару?
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Назва товару не може бути порожньою", nameof(name));
        }
        if (price <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(price), "Ціна має бути більшою за 0");
        }
        this.name = name;
        this.price = price;
        this.stock = stock;
    }

    public string GetName() => this.name;
    public int GetStock() => this.stock;

    //  1. Чому Sell кидає виняток, а не повертає false?
    public decimal Sell(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути більшою за 0");
        }
        if (quantity > this.stock)
        {
            throw new InvalidOperationException($"Недостатньо «{this.name}» на складі: є {this.stock}, потрібно {quantity}");
        }
        this.stock -= quantity;
        return this.price * quantity;
    }
}
