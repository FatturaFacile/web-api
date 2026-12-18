// <copyright file="CostLedgerEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;
using FatturaFacile.Domain.ProjectManagement;

namespace FatturaFacile.Application.ProjectManagement.Evm;

/// <summary>A line of the analytical cost ledger of a project.</summary>
public sealed record CostLedgerEntryDto
{
    /// <summary>Gets the line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the task (WBS node).</summary>
    public Guid? WbsNodeId { get; init; }

    /// <summary>Gets the cost centre.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets where the line comes from.</summary>
    public string SourceType { get; init; } = string.Empty;

    /// <summary>Gets the source document.</summary>
    public string SourceDocumentId { get; init; } = string.Empty;

    /// <summary>Gets the number of the source document.</summary>
    public string? SourceDocumentReference { get; init; }

    /// <summary>Gets the committed amount in the document currency.</summary>
    [FixedScaleDecimal(4)]
    public decimal CommittedAmount { get; init; }

    /// <summary>Gets the actual amount in the document currency.</summary>
    [FixedScaleDecimal(4)]
    public decimal ActualAmount { get; init; }

    /// <summary>Gets the currency of the document.</summary>
    public string CurrencyCode { get; init; } = string.Empty;

    /// <summary>Gets the exchange rate.</summary>
    [FixedScaleDecimal(8)]
    public decimal ExchangeRate { get; init; }

    /// <summary>Gets the committed amount in the company currency.</summary>
    [FixedScaleDecimal(4)]
    public decimal BaseCurrencyCommittedAmount { get; init; }

    /// <summary>Gets the actual amount in the company currency.</summary>
    [FixedScaleDecimal(4)]
    public decimal BaseCurrencyActualAmount { get; init; }

    /// <summary>Gets the posting day.</summary>
    public DateOnly PostingDate { get; init; }

    /// <summary>Gets a value indicating whether the line is reconciled.</summary>
    public bool IsReconciled { get; init; }

    /// <summary>Gets the reconciliation reference.</summary>
    public string? ReconciliationRef { get; init; }

    /// <summary>Builds the answer of a line.</summary>
    /// <param name="line">The line.</param>
    /// <returns>The answer.</returns>
    public static CostLedgerEntryDto From(PrjCostLedgerEntry line)
    {
        ArgumentNullException.ThrowIfNull(line);
        return new CostLedgerEntryDto
        {
            Id = line.Id,
            ProjectId = line.ProjectId,
            WbsNodeId = line.WbsNodeId,
            CostCenterId = line.CostCenterId,
            SourceType = line.SourceType,
            SourceDocumentId = line.SourceDocumentId,
            SourceDocumentReference = line.SourceDocumentReference,
            CommittedAmount = line.CommittedAmount,
            ActualAmount = line.ActualAmount,
            CurrencyCode = line.CurrencyCode,
            ExchangeRate = line.ExchangeRate,
            BaseCurrencyCommittedAmount = line.BaseCurrencyCommittedAmount,
            BaseCurrencyActualAmount = line.BaseCurrencyActualAmount,
            PostingDate = line.PostingDate,
            IsReconciled = line.IsReconciled,
            ReconciliationRef = line.ReconciliationRef,
        };
    }
}
