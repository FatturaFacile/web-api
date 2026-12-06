// <copyright file="DeclarationTerms.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The terms of a declaration of intent that can be rewritten.
/// </summary>
/// <param name="ContactId">The customer or supplier the declaration is exchanged with.</param>
/// <param name="Direction">The direction (see <see cref="DeclarationDirections"/>).</param>
/// <param name="ProtocolNumber">The protocol number given by the tax agency.</param>
/// <param name="ReceiptDate">The receipt date.</param>
/// <param name="Year">The year the declaration refers to.</param>
/// <param name="PlafondAmount">The ceiling.</param>
/// <param name="ValidFrom">The first day of validity.</param>
/// <param name="ValidTo">The last day of validity.</param>
/// <param name="Notes">The notes.</param>
public sealed record DeclarationTerms(
    Guid ContactId,
    string Direction,
    string ProtocolNumber,
    DateOnly ReceiptDate,
    int Year,
    decimal PlafondAmount,
    DateOnly ValidFrom,
    DateOnly ValidTo,
    string? Notes = null);
