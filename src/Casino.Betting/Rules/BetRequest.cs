namespace Casino.Betting.Rules;

public sealed record BetRequest(Guid WalletId, decimal Stake, DateTimeOffset Timestamp);
