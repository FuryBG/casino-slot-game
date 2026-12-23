namespace Casino.Wallet.Rules;

public sealed record WalletRequest(Guid WalletId, WalletOperation Operation, decimal Amount, DateTimeOffset Timestamp);
