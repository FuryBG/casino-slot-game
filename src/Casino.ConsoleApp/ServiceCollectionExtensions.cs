using Casino.Betting;
using Casino.Betting.Events;
using Casino.ConsoleApp.Commands;
using Casino.ConsoleApp.Events;
using Casino.ConsoleApp.Rules;
using Casino.Game;
using Casino.Messaging;
using Casino.Wallet;
using Casino.Wallet.Events;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Casino.ConsoleApp;

internal static class ServiceCollectionExtensions
{
    public static IServiceCollection AddCasinoConsole(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMessaging();
        services.AddWallet(configuration);
        services.AddSlotGame(configuration);
        services.AddBetting(configuration);

        // the rules of this casino: one for bets, one for the wallet
        services.AddStakeLimit(configuration);
        services.AddDailyDepositLimit(configuration);

        services.AddSingleton<IWalletEventSink, EventBusForwarder>();
        services.AddSingleton<IBettingEventSink, EventBusForwarder>();
        services.AddSingleton(typeof(IEventHandler<>), typeof(EventLogHandler<>));

        // the order of the commands is the order in the usage message
        services.AddSingleton<ICommand, DepositCommand>();
        services.AddSingleton<ICommand, WithdrawCommand>();
        services.AddSingleton<ICommand, BetCommand>();
        services.AddSingleton<ICommand, HistoryCommand>();
        services.AddSingleton<TextReader>(Console.In);
        services.AddSingleton<TextWriter>(Console.Out);
        services.AddSingleton(new PlayerSession(Guid.CreateVersion7()));
        services.AddSingleton<CommandLoop>();

        return services;
    }

    public static IServiceCollection AddStakeLimit(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<StakeLimitOptions>()
            .Bind(configuration.GetSection(StakeLimitOptions.SectionName))
            .Validate(options => options.MaxStake > 0, "StakeLimit: MaxStake must be positive.")
            .ValidateOnStart();

        return services.AddBetRule<StakeLimitRule>();
    }

    public static IServiceCollection AddDailyDepositLimit(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DailyDepositLimitOptions>()
            .Bind(configuration.GetSection(DailyDepositLimitOptions.SectionName))
            .Validate(options => options.MaxDeposit > 0, "DailyDepositLimit: MaxDeposit must be positive.")
            .ValidateOnStart();

        return services.AddWalletRule<DailyDepositLimitRule>();
    }
}
