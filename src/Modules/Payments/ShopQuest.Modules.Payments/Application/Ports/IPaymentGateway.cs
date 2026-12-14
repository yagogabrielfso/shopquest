namespace ShopQuest.Modules.Payments.Application.Ports;

public interface IPaymentGateway
{
    Task<bool> AuthorizeAsync(Guid paymentId, decimal amount, CancellationToken ct = default);
}
