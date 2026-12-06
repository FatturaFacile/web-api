// <copyright file="CustomerCreditStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The credit status of a customer: limit, exposure, utilization, decision and active overrides.
/// </summary>
/// <param name="CustomerId">The customer.</param>
/// <param name="AsOf">The day of the status.</param>
/// <param name="Limit">The limit in force.</param>
/// <param name="Exposure">The exposure.</param>
/// <param name="UtilizationPercent">The utilization of the limit, when there is one.</param>
/// <param name="AvailableCredit">The credit left, when there is a limit.</param>
/// <param name="InsuredCover">The insured cover.</param>
/// <param name="UninsuredExposure">The exposure not covered by the insurance.</param>
/// <param name="IsCreditHold">Whether the customer is on credit hold.</param>
/// <param name="IsBlocked">Whether new orders are blocked.</param>
/// <param name="Decision">The decision for a new order.</param>
/// <param name="Overrides">The active overrides.</param>
public sealed record CustomerCreditStatusDto(
    Guid CustomerId,
    DateOnly AsOf,
    CreditLimitDto? Limit,
    CreditExposureDto Exposure,
    string? UtilizationPercent,
    string? AvailableCredit,
    [property: FixedScaleDecimal(2)] decimal InsuredCover,
    [property: FixedScaleDecimal(2)] decimal UninsuredExposure,
    bool IsCreditHold,
    bool IsBlocked,
    CreditDecisionDto Decision,
    IReadOnlyList<CreditOverrideDto> Overrides);
