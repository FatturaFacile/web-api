// <copyright file="ExchangeRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Settings;

/// <summary>
/// The rate that converts one unit of a source currency into a target currency on a day (Laravel "exchange_rates").
/// A tenant stores its own copy of the central bank rates.
/// </summary>
/// <param name="source">The source currency, a three-letter ISO 4217 code.</param>
/// <param name="target">The target currency, a three-letter ISO 4217 code.</param>
/// <param name="effectiveDate">The day the rate applies to.</param>
/// <param name="rate">The rate, greater than zero.</param>
/// <exception cref="ArgumentOutOfRangeException">A currency is not three characters long or the rate is not positive.</exception>
public sealed class ExchangeRate(string source, string target, DateOnly effectiveDate, decimal rate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The number of decimals a rate keeps.
    /// </summary>
    public const int RateDecimals = 6;

    private const int CurrencyLength = 3;

    /// <summary>
    /// Gets the owning tenant, or <see langword="null"/> for a global rate.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the source currency.
    /// </summary>
    public string Source { get; } = EnsureCurrency(source, nameof(source));

    /// <summary>
    /// Gets the target currency.
    /// </summary>
    public string Target { get; } = EnsureCurrency(target, nameof(target));

    /// <summary>
    /// Gets the rate.
    /// </summary>
    public decimal Rate { get; private set; } = EnsureRate(rate);

    /// <summary>
    /// Gets the day the rate applies to.
    /// </summary>
    public DateOnly EffectiveDate { get; } = effectiveDate;

    /// <summary>
    /// Gets the rate type ("mid" by default).
    /// </summary>
    public string RateType { get; private set; } = ExchangeRateTypes.Mid;

    /// <summary>
    /// Gets where the rate comes from ("manual" by default).
    /// </summary>
    public string RateSource { get; } = "manual";

    /// <summary>
    /// Gets a value indicating whether the rate was derived from other rates.
    /// </summary>
    public bool IsDerived { get; }

    /// <summary>
    /// Gets the version of the rate.
    /// </summary>
    public int Version { get; private set; } = 1;

    /// <summary>
    /// Gets the rate that replaced this one, when it was superseded.
    /// </summary>
    public Guid? SupersededBy { get; private set; }

    /// <summary>
    /// Gets the reason of a manual rate.
    /// </summary>
    public string? Reason { get; private set; }

    /// <summary>
    /// Gets the contract the rate refers to.
    /// </summary>
    public string? ContractReference { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the rate is the reference rate in force: a middle rate that no newer version replaced.
    /// </summary>
    public bool IsReferenceRate => SupersededBy is null && string.Equals(RateType, ExchangeRateTypes.Mid, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Describes a rate entered by the company.
    /// </summary>
    /// <param name="rateType">The kind of rate, one of <see cref="ExchangeRateTypes"/>.</param>
    /// <param name="version">The version of the pair, type and day, from 1.</param>
    /// <param name="reason">The reason, or <see langword="null"/>.</param>
    /// <param name="contractReference">The contract, or <see langword="null"/>.</param>
    public void Describe(string rateType, int version, string? reason, string? contractReference)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(rateType);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(version);
        RateType = rateType;
        Version = version;
        Reason = reason;
        ContractReference = contractReference;
    }

    /// <summary>
    /// Marks the rate as replaced by a newer version; it stays as history.
    /// </summary>
    /// <param name="rateId">The newer rate.</param>
    public void Supersede(Guid rateId) => SupersededBy = rateId;

    /// <summary>
    /// Replaces the rate value, rounded to <see cref="RateDecimals"/> decimals.
    /// </summary>
    /// <param name="rate">The rate, greater than zero.</param>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rate"/> is not positive.</exception>
    public void ChangeRate(decimal rate) => Rate = EnsureRate(rate);

    private static string EnsureCurrency(string? currency, string parameterName)
    {
        var trimmed = currency?.Trim().ToUpperInvariant();
        return trimmed is { Length: CurrencyLength }
            ? trimmed
            : throw new ArgumentOutOfRangeException(parameterName, currency, "The currency must have three characters.");
    }

    private static decimal EnsureRate(decimal rate) =>
        rate > 0
            ? Math.Round(rate, RateDecimals, MidpointRounding.AwayFromZero)
            : throw new ArgumentOutOfRangeException(nameof(rate), rate, "The rate must be greater than zero.");
}
