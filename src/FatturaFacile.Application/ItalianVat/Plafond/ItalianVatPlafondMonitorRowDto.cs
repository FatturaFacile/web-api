// <copyright file="ItalianVatPlafondMonitorRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.ItalianVat.Plafond;

/// <summary>
/// The erosion of the plafond of one declaration.
/// </summary>
/// <param name="Id">The declaration.</param>
/// <param name="ContactId">The customer.</param>
/// <param name="ContactName">The name of the customer.</param>
/// <param name="ProtocolNumber">The protocol number.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="Plafond">The ceiling.</param>
/// <param name="Consumed">The consumed amount.</param>
/// <param name="Residual">What is left.</param>
/// <param name="UsagePercentage">The used share.</param>
/// <param name="Status">"revoked", "expired", "not_yet_valid", "exhausted" or "active".</param>
/// <param name="Alert">"critical", "warning" or "ok".</param>
/// <param name="DaysToExpiry">The days from the date to the end of validity, negative when expired.</param>
public sealed record ItalianVatPlafondMonitorRowDto(
    Guid Id,
    Guid ContactId,
    string ContactName,
    string ProtocolNumber,
    DateOnly ValidFrom,
    DateOnly ValidTo,
    [property: FixedScaleDecimal(2)] decimal Plafond,
    [property: FixedScaleDecimal(2)] decimal Consumed,
    [property: FixedScaleDecimal(2)] decimal Residual,
    [property: FixedScaleDecimal(2)] decimal UsagePercentage,
    string Status,
    string Alert,
    int DaysToExpiry);
