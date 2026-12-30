// <copyright file="RunDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>An allocation run with its distribution, invoices and cost sources.</summary>
public sealed record RunDetailDto : RunDto
{
    /// <summary>Gets the distribution per recipient.</summary>
    public IReadOnlyList<RunByAgreementDto> ByAgreement { get; init; } = [];

    /// <summary>Gets the cost base waterfall.</summary>
    public IReadOnlyList<RunWaterfallStepDto> Waterfall { get; init; } = [];

    /// <summary>Gets the recharged costs.</summary>
    public IReadOnlyList<RunCostSourceDto> CostSources { get; init; } = [];

    /// <summary>Gets the invoices.</summary>
    public IReadOnlyList<RunInvoiceDto> Invoices { get; init; } = [];

    /// <summary>Gets the benefit test dossier of the run; always empty until the dossiers are available.</summary>
    public DossierDto? Dossier { get; init; }
}
