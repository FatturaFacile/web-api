// <copyright file="ChainDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The full graph of a chain (Laravel "ChainDetailResource"): the plan, the links with their VAT breakdown, the deposits, the deduction
/// lines of the final invoice, the multi-VAT analytical matrix and the ledger entries the documents posted.
/// </summary>
public sealed record ChainDetailDto : ChainDto
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ChainDetailDto"/> class from the chain as the lists show it.
    /// </summary>
    /// <param name="chain">The chain.</param>
    public ChainDetailDto(ChainDto chain)
        : base(chain)
    {
    }

    /// <summary>Gets the installments of the plan.</summary>
    public IReadOnlyList<InstallmentDto> Installments { get; init; } = [];

    /// <summary>Gets the links of the analytical ledger.</summary>
    public IReadOnlyList<LinkDto> Links { get; init; } = [];

    /// <summary>Gets the deposits.</summary>
    public IReadOnlyList<DepositDto> Deposits { get; init; } = [];

    /// <summary>Gets the deduction lines of the final invoice.</summary>
    public IReadOnlyList<DeductionLineDto> DeductionLines { get; init; } = [];

    /// <summary>Gets the analytical matrix per VAT rate.</summary>
    public IReadOnlyList<VatMatrixRowDto> VatMatrix { get; init; } = [];

    /// <summary>Gets the ledger entries posted by the documents and deposits.</summary>
    public IReadOnlyList<JournalEntryRefDto> JournalEntries { get; init; } = [];
}
