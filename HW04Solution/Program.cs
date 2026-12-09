/*
    ======================================================================================================================================
                                                 ДОМАШНЄ ЗАВДАННЯ 04 тема: винятки, TryParse
    ======================================================================================================================================
*/

using Shop;                                           // Product, Order і Discount — в окремих файлах

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.InputEncoding = System.Text.Encoding.UTF8;

// ===================================== РІВЕНЬ 1 =====================================

// Додавання товару в каталог: дані приходять від користувача, тому ArgumentException тут перехоплюємо
Console.Write("Назва нового товару: ");
string name = Console.ReadLine() ?? "";
Console.Write("Ціна, грн: ");
if (!int.TryParse(Console.ReadLine(), out int newPrice))
{
    newPrice = 0;
}
try
{
    Product newProduct = new Product(name, newPrice, 10);
    Console.WriteLine($"Додано в каталог: {newProduct.GetName()}");    // не виконається, якщо конструктор кинув виняток
}
catch (ArgumentException ex)                          // ArgumentOutOfRangeException — нащадок ArgumentException
{
    Console.WriteLine($"Товар не створено: {ex.Message}");
}

Product laptop = new Product("Ноутбук", 25000, 5);
decimal revenue = 0;
for (int i = 0; i < 3; i++)
{
    Console.Write($"Скільки продати «{laptop.GetName()}»: ");
    //  2. Чому кількість читається через int.TryParse, а не через int.Parse з catch (FormatException)?
    if (!int.TryParse(Console.ReadLine(), out int quantity))
    {
        Console.WriteLine("Введіть ціле число");
        continue;
    }
    try
    {
        revenue += laptop.Sell(quantity);
        Console.WriteLine($"Продано {quantity} шт.");
    }
    catch (ArgumentOutOfRangeException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine(ex.Message);
    }
    //  4. Чому «На складі: …» виводиться і після вдалого продажу, і після помилки?
    finally
    {
        Console.WriteLine($"На складі: {laptop.GetStock()}");
    }
}
Console.WriteLine($"Виручка: {revenue} грн");

// ===================================== РІВЕНЬ 2 =====================================

Product mouse = new Product("Мишка", 600, 4);
Order order = new Order();
int[] additions = { 3, 2 };
foreach (int quantity in additions)
{
    try
    {
        order.Add(mouse, quantity);
        Console.WriteLine($"Додано: {quantity} шт.");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"Не додано: {ex.Message}");
    }
}
order.PrintInfo();
Console.WriteLine($"Мишок на складі: {mouse.GetStock()}");

Console.Write("Знижка, %: ");
if (!int.TryParse(Console.ReadLine(), out int percent))
{
    percent = 0;
}
try
{
    decimal toPay = Discount.Apply(order.GetTotal(), percent);   // статичний метод — через ім'я класу, без об'єкта
    Console.WriteLine($"До сплати зі знижкою {percent} %: {toPay} грн");
}
catch (ArgumentOutOfRangeException ex)
{
    Console.WriteLine(ex.Message);
}

/*
    1. Чому Sell кидає виняток, а не повертає false?
    2. Чому кількість читається через int.TryParse, а не через int.Parse з catch (FormatException)?
    3. Навіщо перевіряти назву й ціну саме в конструкторі Product, а не в Program.cs перед створенням товару?
    4. Чому «На складі: …» виводиться і після вдалого продажу, і після помилки?
    5. (Рівень 2) Чому після невдалого додавання замовлення не змінилося, хоча в Order.Add немає try / catch?
    6. (Рівень 2) Чому Discount.Apply — статичний метод, а Sell — ні?

    ВІДПОВІДІ НА ЧАСТИНУ «ПОЯСНИ» (еталон для розбору)

    1. 

    2. 

    3. 

    4. 

    5. 

    6. 

*/
