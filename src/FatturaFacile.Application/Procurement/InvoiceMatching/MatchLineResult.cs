// <copyright file="MatchLineResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// The comparison of one invoice line (Laravel "MatchLineResult").
/// </summary>
/// <param name="LineNumber">The position of the line in the run.</param>
/// <param name="PassiveInvoiceLineId">The invoice line.</param>
/// <param name="PurchaseOrderLineId">The order line it was aligned to.</param>
/// <param name="Description">The description of the invoice line.</param>
/// <param name="Status">The outcome (see <see cref="InvoiceMatchLineStatuses"/>).</param>
/// <param name="Figures">The quantities and amounts.</param>
/// <param name="ToleranceRuleId">The tolerance rule applied.</param>
/// <param name="Reasons">The discrepancy reasons.</param>
public sealed record MatchLineResult(
    int LineNumber,
    Guid? PassiveInvoiceLineId,
    Guid? PurchaseOrderLineId,
    string? Description,
    string Status,
    InvoiceMatchLineFigures Figures,
    Guid? ToleranceRuleId,
    IReadOnlyList<string> Reasons)
{
    /// <summary>
    /// Gets a value indicating whether the line is a discrepancy.
    /// </summary>
    public bool IsBlocking => InvoiceMatchLineStatuses.IsBlocking(Status);
}
