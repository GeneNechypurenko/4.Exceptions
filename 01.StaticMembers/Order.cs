namespace Shop;

internal class Order
{
    private static int createdCount;                  // одне поле на весь клас, а не в кожного об'єкта; за замовчуванням 0

    private int number;
    private string customer;

    public Order(string customer)
    {
        // До статичного поля звертаємося через ім'я класу: воно не належить об'єкту, тому this тут не підходить
        Order.createdCount++;
        this.number = 1000 + Order.createdCount;
        this.customer = customer;
    }

    // Статичний метод не має this, тому бачить лише статичні члени класу
    public static int GetCreatedCount() => Order.createdCount;

    public void PrintInfo() => Console.WriteLine($"Замовлення №{this.number} ({this.customer})");
}
