// <copyright file="CreditNoteRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// A credit note against an advance invoice, partial or total.
/// </summary>
/// <param name="Mode">How the credit is stated, see <see cref="CreditNoteModes"/>.</param>
/// <param name="Amount">The gross to credit, for the "amount" mode.</param>
/// <param name="Lines">The net to credit per VAT rate, for the "lines" mode.</param>
/// <param name="Date">The date of the credit note; today when omitted.</param>
/// <param name="Reason">The reason, printed in the notes.</param>
public sealed record CreditNoteRequest(string Mode, decimal? Amount, IReadOnlyList<CreditLineRequest>? Lines, DateOnly? Date, string? Reason);
