// <copyright file="DeclarationOfIntentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.DeclarationsOfIntent;

/// <summary>
/// A declaration of intent, as the invoicing API returns it (the amounts are decimal strings, as the Laravel API sends them).
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ContactId">The customer or supplier.</param>
/// <param name="Direction">The direction ("received" or "issued").</param>
/// <param name="ProtocolNumber">The protocol number.</param>
/// <param name="ReceiptDate">The receipt date.</param>
/// <param name="Year">The year.</param>
/// <param name="PlafondAmount">The ceiling.</param>
/// <param name="ConsumedAmount">The consumed part of the ceiling.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="Notes">The notes.</param>
/// <param name="CreatedAt">The creation time.</param>
public sealed record DeclarationOfIntentDto(
    Guid Id,
    Guid ContactId,
    string Direction,
    string ProtocolNumber,
    DateOnly ReceiptDate,
    int Year,
    [property: FixedScaleDecimal(2)] decimal PlafondAmount,
    [property: FixedScaleDecimal(2)] decimal ConsumedAmount,
    DateOnly ValidFrom,
    DateOnly ValidTo,
    string? Notes,
    DateTime? CreatedAt)
{
    /// <summary>
    /// Gets the part of the ceiling not consumed yet.
    /// </summary>
    [FixedScaleDecimal(2)]
    public decimal ResidualAmount => PlafondAmount - ConsumedAmount;
}
