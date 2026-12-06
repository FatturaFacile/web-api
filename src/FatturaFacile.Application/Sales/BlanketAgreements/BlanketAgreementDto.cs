// <copyright file="BlanketAgreementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// A blanket agreement, as the API returns it (Laravel "BlanketAgreementResource"; the amounts are decimal strings).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="AgreementNumber">The number taken from the series.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="CurrencyCode">The currency.</param>
/// <param name="ExchangeRate">The exchange rate.</param>
/// <param name="AgreementType">The way the agreement is consumed.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="Status">The status.</param>
/// <param name="TotalCommittedAmount">The committed amount.</param>
/// <param name="TotalCalledOffAmount">The amount called off so far.</param>
/// <param name="PricingLockMode">How a call-off is priced.</param>
/// <param name="OverReleaseTolerancePercent">The percentage a release may exceed the balance by.</param>
/// <param name="PaymentTerms">The payment terms.</param>
/// <param name="Incoterms">The incoterms.</param>
/// <param name="Notes">The notes.</param>
/// <param name="RenewedFromId">The renewed agreement.</param>
/// <param name="ActivatedAt">The activation time.</param>
/// <param name="ClosedAt">The closing time.</param>
public sealed record BlanketAgreementDto(
    Guid Id,
    string AgreementNumber,
    Guid ContactId,
    string CurrencyCode,
    [property: FixedScaleDecimal(6)] decimal ExchangeRate,
    string AgreementType,
    DateOnly ValidFrom,
    DateOnly ValidTo,
    string Status,
    [property: FixedScaleDecimal(4)] decimal TotalCommittedAmount,
    [property: FixedScaleDecimal(4)] decimal TotalCalledOffAmount,
    string PricingLockMode,
    [property: FixedScaleDecimal(2)] decimal OverReleaseTolerancePercent,
    string? PaymentTerms,
    string? Incoterms,
    string? Notes,
    Guid? RenewedFromId,
    DateTime? ActivatedAt,
    DateTime? ClosedAt)
{
    /// <summary>
    /// Gets the name of the customer.
    /// </summary>
    public string? CustomerName { get; init; }

    /// <summary>
    /// Gets the days from today to the end of the validity (negative once it is over).
    /// </summary>
    public int DaysToExpiry { get; init; }

    /// <summary>
    /// Gets the lines, omitted in the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<BlanketAgreementLineDto>? Lines { get; init; }

    /// <summary>
    /// Gets the committed amount not called off yet.
    /// </summary>
    [FixedScaleDecimal(4)]
    public decimal RemainingAmount => BlanketAgreementMath.Truncate(TotalCommittedAmount - TotalCalledOffAmount);

    /// <summary>
    /// Gets the share of the committed amount called off, as a percentage.
    /// </summary>
    [FixedScaleDecimal(2)]
    public decimal CalledOffPercentage => BlanketAgreementMath.Percentage(TotalCalledOffAmount, TotalCommittedAmount);
}
