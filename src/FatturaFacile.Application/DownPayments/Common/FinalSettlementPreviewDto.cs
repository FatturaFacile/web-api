// <copyright file="FinalSettlementPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// What the final settlement invoice will state, with the references of the XML and the closing entry of the customer advances.
/// </summary>
/// <param name="ChainId">The chain.</param>
/// <param name="Currency">The currency.</param>
/// <param name="SupplyLines">The supply.</param>
/// <param name="DeductionLines">The deductions.</param>
/// <param name="Totals">The totals.</param>
/// <param name="LinkedDocuments">The advance invoices referenced.</param>
/// <param name="JournalPreview">The lines the invoice will post.</param>
/// <param name="Blockers">What stops the settlement.</param>
public sealed record FinalSettlementPreviewDto(
    Guid ChainId,
    string Currency,
    IReadOnlyList<SettlementSupplyLineDto> SupplyLines,
    IReadOnlyList<DeductionRow> DeductionLines,
    SettlementTotalsDto Totals,
    IReadOnlyList<LinkedDocumentDto> LinkedDocuments,
    IReadOnlyList<JournalPreviewLineDto> JournalPreview,
    IReadOnlyList<SettlementBlocker> Blockers);
