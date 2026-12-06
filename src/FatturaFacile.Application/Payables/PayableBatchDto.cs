// <copyright file="PayableBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Payables;

/// <summary>
/// A payment run in the contract of the web client (Laravel "AccountingPayablesPresenter::batch"). The client names differ from
/// the domain ones: "pending_approval" for "pending_cfo_approval", "approved" for "authorized".
/// </summary>
/// <param name="Id">The batch ("preview" for an unsaved preview).</param>
/// <param name="Number">The number of the batch; <see langword="null"/> for a preview.</param>
/// <param name="Status">The client status.</param>
/// <param name="CutoffDate">The cutoff date.</param>
/// <param name="Currency">The currency.</param>
/// <param name="PrioritizeSkonto">Whether the cash discount is taken.</param>
/// <param name="Totals">The totals.</param>
/// <param name="Transfers">The transfers, with the invoices they pay.</param>
/// <param name="SetOffs">The credit notes offset.</param>
/// <param name="Approval">The decision of the CFO, when taken.</param>
/// <param name="ExecutedAt">When the batch was executed (ISO 8601).</param>
/// <param name="CreatedAt">When the batch was created (ISO 8601).</param>
public sealed record PayableBatchDto(
    string Id,
    string? Number,
    string Status,
    DateOnly CutoffDate,
    string Currency,
    bool PrioritizeSkonto,
    PayableBatchTotalsDto Totals,
    IReadOnlyList<PayableBatchTransferDto> Transfers,
    IReadOnlyList<PayableBatchSetOffDto> SetOffs,
    PayableBatchApprovalDto? Approval,
    string? ExecutedAt,
    string CreatedAt);
