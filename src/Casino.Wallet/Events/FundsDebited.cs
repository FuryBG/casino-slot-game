using Casino.Wallet.Ledger;

namespace Casino.Wallet.Events;

public sealed record FundsDebited(LedgerEntry Entry);
