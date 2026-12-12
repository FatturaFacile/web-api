// <copyright file="RmaSourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// An original sale a return can refer to, with the state of its return window and warranty and its returnable lines.
/// </summary>
/// <param name="Type">The kind of source: "invoice" or "sales_order".</param>
/// <param name="Id">The invoice or the sales order.</param>
/// <param name="Number">The document number.</param>
/// <param name="Date">The date of the sale.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="FiscalCountry">The fiscal regime of the sale.</param>
/// <param name="Currency">The currency of the sale.</param>
/// <param name="WindowDays">The return window of the policy, in days.</param>
/// <param name="WithinWindow">Whether the return window is still open.</param>
/// <param name="WarrantyEndsOn">The last day of the warranty.</param>
/// <param name="WithinWarranty">Whether the warranty is still running.</param>
/// <param name="DaysSinceSale">The days since the sale.</param>
/// <param name="Lines">The lines with their returnable quantity.</param>
public sealed record RmaSourceDto(
    string Type,
    Guid Id,
    string Number,
    DateOnly Date,
    Guid CustomerId,
    string FiscalCountry,
    string Currency,
    int WindowDays,
    bool WithinWindow,
    DateOnly WarrantyEndsOn,
    bool WithinWarranty,
    int DaysSinceSale,
    IReadOnlyList<RmaSourceLineDto> Lines);
