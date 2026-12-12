namespace ShopQuest.Modules.Orders.Tests;

using ShopQuest.Modules.Orders.Domain;

public class OrderTests
{
    [Fact]
    public void EmptyOrderIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Order.Place([]));
    }

    [Fact]
    public void TotalIsTheSumOfTheLines()
    {
        var order = Order.Place([new OrderLine(Guid.NewGuid(), 2, 10m), new OrderLine(Guid.NewGuid(), 1, 5m)]);
        Assert.Equal(25m, order.Total);
    }

    [Fact]
    public void PaidOrderCannotBePaidAgain()
    {
        var order = Order.Place([new OrderLine(Guid.NewGuid(), 1, 10m)]);
        order.MarkPaid();
        Assert.Throws<InvalidOperationException>(order.MarkPaid);
    }
}
