namespace Shop;

// Статичний клас: лише статичні члени, об'єкт створити не можна
internal static class Vat
{
    public const int Rate = 20;                       // ставка ПДВ, %; const у класі — теж член класу: Vat.Rate

    // Гроші округлюють до копійок: Math.Round — теж статичний метод статичного класу Math
    public static decimal AddTo(decimal price) => Math.Round(price + price * Vat.Rate / 100, 2);
}
