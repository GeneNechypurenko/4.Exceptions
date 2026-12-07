namespace Shop;

internal class Product
{
    private string name;
    private decimal price;
    private int stock;

    public Product(string name, decimal price, int stock)
    {
        // Якщо конструктор кидає виняток, об'єкт не створюється: товару з неправильними даними просто не існує
        if (string.IsNullOrWhiteSpace(name))
        {
            // Другий аргумент — ім'я параметра з помилкою; nameof(name) замість "name" оновиться при перейменуванні
            throw new ArgumentException("Назва товару не може бути порожньою", nameof(name));
        }
        if (price <= 0)
        {
            // У ArgumentOutOfRangeException навпаки: спершу ім'я параметра, потім повідомлення
            throw new ArgumentOutOfRangeException(nameof(price), "Ціна має бути більшою за 0");
        }
        this.name = name;
        this.price = price;
        this.stock = stock;
    }

    public decimal Sell(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(quantity), "Кількість має бути більшою за 0");
        }
        if (quantity > this.stock)
        {
            // Аргумент коректний, але стан об'єкта не дозволяє виконати операцію
            throw new InvalidOperationException($"Недостатньо «{this.name}» на складі: є {this.stock}, потрібно {quantity}");
        }
        this.stock -= quantity;
        return this.price * quantity;
    }

    public void PrintInfo() => Console.WriteLine($"{this.name}: {this.price} грн, на складі {this.stock}");
}
