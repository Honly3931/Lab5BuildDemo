using log4net;
using Newtonsoft.Json;

log4net.Config.BasicConfigurator.Configure();
ILog log = LogManager.GetLogger(typeof(Program));
log.Info("Программа запущена");

var product = new Product("Ноутбук", 75000m, 5);
log.Info($"Создан товар: {product.Name}");

var cart = new Cart();
cart.Add(product, 2);
log.Info("Товар добавлен в корзину");

decimal total = cart.TotalPrice();
Console.WriteLine($"Общая стоимость: {total} руб.");
log.Info($"Рассчитана общая стоимость: {total}");

var result = new PaymentResult
{
    Status = "success",
    TransactionId = "tx_real"
};

string json = JsonConvert.SerializeObject(result, Formatting.Indented);
Console.WriteLine("Результат платежа:");
Console.WriteLine(json);

log.Info($"Платёж обработан: {result.Status}, {result.TransactionId}");
log.Info("Программа завершена");

Console.ReadKey();

public class Product
{
    public string Name { get; }
    public decimal Price { get; }
    public int Stock { get; }

    public Product(string name, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Название не может быть пустым");
        if (price < 0)
            throw new ArgumentException("Цена не может быть отрицательной");
        if (stock < 0)
            throw new ArgumentException("Количество не может быть отрицательным");

        Name = name;
        Price = price;
        Stock = stock;
    }
}

public class Cart
{
    private readonly List<(Product Product, int Qty)> _items = new();

    public void Add(Product product, int qty)
    {
        if (qty <= 0)
            throw new ArgumentException("Количество должно быть положительным");
        if (qty > product.Stock)
            throw new ArgumentException("Недостаточно товара на складе");
        _items.Add((product, qty));
    }

    public decimal TotalPrice()
    {
        decimal total = 0;
        foreach (var (p, q) in _items)
            total += p.Price * q;
        return total;
    }
}

public class PaymentResult
{
    public string Status { get; set; } = "success";
    public string TransactionId { get; set; } = string.Empty;
}