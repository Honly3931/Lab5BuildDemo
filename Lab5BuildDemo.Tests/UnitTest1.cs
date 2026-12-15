using Xunit;

public class CartTests
{
    [Fact]
    public void Add_TwoItems_TotalIsSum()
    {
        var product = new Product("Ноутбук", 75000m, 5);
        var cart = new Cart();
        cart.Add(product, 2);

        decimal total = cart.TotalPrice();

        Assert.Equal(150000m, total);
    }

    [Fact]
    public void Add_MoreThanStock_Throws()
    {
        var product = new Product("Ноутбук", 75000m, 5);
        var cart = new Cart();

        Assert.Throws<ArgumentException>(() => cart.Add(product, 10));
    }
}