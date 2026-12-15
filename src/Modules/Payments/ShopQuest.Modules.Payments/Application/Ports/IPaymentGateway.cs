namespace ShopQuest.Modules.Payments.Application.Ports;

public interface IPaymentGateway
{
    Task<bool> AuthorizeAsync(string idempotencyKey, decimal amount, CancellationToken ct = default);
}
