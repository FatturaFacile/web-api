// <copyright file="SimulatedOpenBankingGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Treasury.OpenBanking;

namespace FatturaFacile.Infrastructure.Treasury;

/// <summary>
/// The "local" and "sandbox" simulators (Laravel "LocalOpenBankingGateway" and "SandboxOpenBankingGateway"): they never reach a bank and
/// cannot be used in production. The sandbox one gives three movements a day; the local one none.
/// </summary>
/// <param name="driver">The driver, "local" or "sandbox".</param>
/// <param name="production">Whether the application runs in production.</param>
/// <param name="clock">The clock.</param>
public sealed class SimulatedOpenBankingGateway(string driver, bool production, IDateTimeProvider clock) : IOpenBankingGateway
{
    /// <summary>The driver that gives movements.</summary>
    public const string Sandbox = "sandbox";

    /// <summary>The driver that gives none.</summary>
    public const string Local = "local";

    private const int ConsentDays = 90;

    private static readonly (string Key, decimal Amount, string Name, string Text)[] Movements =
    [
        ("IN-1", 1250.00m, "Sandbox customer A", "Payment invoice 2026/001"),
        ("IN-2", 380.50m, "Sandbox customer B", "Settlement invoice 2026/002"),
        ("OUT-1", -95.00m, "Sandbox supplier", "Supplier invoice 77"),
    ];

    /// <inheritdoc/>
    public string Name => driver;

    /// <inheritdoc/>
    public bool IsAvailable => !production;

    /// <inheritdoc/>
    public Task<OpenBankingGrant> RequestConsentAsync(string iban, CancellationToken cancellationToken)
    {
        AssertAvailable();
        var prefix = driver.ToUpperInvariant();
        return Task.FromResult(new OpenBankingGrant(
            $"{prefix}-{Guid.CreateVersion7()}",
            $"{driver}-{Guid.NewGuid():N}",
            "active",
            clock.UtcNow.AddDays(ConsentDays)));
    }

    /// <inheritdoc/>
    public Task<OpenBankingBalanceDto> AccountBalanceAsync(string accessToken, string iban, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(iban);
        AssertAvailable();
        var balance = IsSandbox() ? new OpenBankingBalanceDto(iban, CurrencyOf(iban), 12500.00m) : new OpenBankingBalanceDto(iban, "EUR", 0m);
        return Task.FromResult(balance);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<OpenBankingTransactionDto>> TransactionsAsync(string accessToken, string iban, DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(iban);
        AssertAvailable();
        var rows = new List<OpenBankingTransactionDto>();
        for (var day = from; IsSandbox() && day <= to; day = day.AddDays(1))
        {
            var date = day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            foreach (var (key, amount, name, text) in Movements)
            {
                var hash = Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(iban + date + key)));
                rows.Add(new OpenBankingTransactionDto(
                    "SBX-" + hash[..20],
                    day,
                    amount,
                    CurrencyOf(iban),
                    text,
                    name,
                    CounterpartIban: null,
                    "SBX-" + key + "-" + day.ToString("yyyyMMdd", CultureInfo.InvariantCulture)));
            }
        }

        return Task.FromResult<IReadOnlyList<OpenBankingTransactionDto>>(rows);
    }

    /// <inheritdoc/>
    public Task<OpenBankingReceipt> InitiatePaymentAsync(string accessToken, OpenBankingPaymentOrder order, CancellationToken cancellationToken)
    {
        AssertAvailable();
        return Task.FromResult(new OpenBankingReceipt($"{driver.ToUpperInvariant()}-{Guid.CreateVersion7()}", "simulated"));
    }

    /// <inheritdoc/>
    public Task<string> PaymentStatusAsync(string accessToken, string externalPaymentId, CancellationToken cancellationToken)
    {
        AssertAvailable();
        return Task.FromResult("simulated");
    }

    private static string CurrencyOf(string iban) => iban.StartsWith("CH", StringComparison.OrdinalIgnoreCase) ? "CHF" : "EUR";

    private bool IsSandbox() => string.Equals(driver, Sandbox, StringComparison.Ordinal);

    private void AssertAvailable()
    {
        if (production)
        {
            throw OpenBankingErrors.SimulatorInProduction();
        }
    }
}
