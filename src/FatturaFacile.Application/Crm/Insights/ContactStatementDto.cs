// <copyright file="ContactStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Crm.Insights;

/// <summary>
/// The account statement of a contact up to a date.
/// </summary>
/// <param name="Contact">The contact.</param>
/// <param name="Email">The e-mail address of the contact.</param>
/// <param name="AsOf">The last day included.</param>
/// <param name="Lines">The movements, oldest first.</param>
/// <param name="TotalDue">The balance at the end of the statement.</param>
public sealed record ContactStatementDto(
    ContactSummaryDto Contact,
    string? Email,
    DateTime AsOf,
    IReadOnlyList<ContactStatementLine> Lines,
    [property: FixedScaleDecimal(2)] decimal TotalDue);
