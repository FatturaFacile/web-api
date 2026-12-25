// <copyright file="DossierDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A dossier with its statements and notes.</summary>
public sealed record DossierDetailDto : DossierSummaryDto
{
    /// <summary>Initializes a new instance of the <see cref="DossierDetailDto"/> class.</summary>
    /// <param name="summary">The list fields.</param>
    public DossierDetailDto(DossierSummaryDto summary)
        : base(summary)
    {
    }

    /// <summary>Gets the share capital.</summary>
    public string? ShareCapital { get; init; }

    /// <summary>Gets the options.</summary>
    public JsonNode? Options { get; init; }

    /// <summary>Gets the statements.</summary>
    public StatementsDto Statements { get; init; } = new(BalanceSheet: null, IncomeStatement: null, CashFlow: null);

    /// <summary>Gets the rounding differences.</summary>
    public QuadratureDto? Quadrature { get; init; }

    /// <summary>Gets the reclassification.</summary>
    public ReclassificationDto? Reclassification { get; init; }

    /// <summary>Gets the dimensional threshold check.</summary>
    public EligibilityDto? Eligibility { get; init; }

    /// <summary>Gets the profit allocation proposal.</summary>
    public ProfitAllocationDto? ProfitAllocationProposal { get; init; }

    /// <summary>Gets the hidden reserves configuration and its evaluation.</summary>
    public JsonNode? HiddenReservesConfig { get; init; }

    /// <summary>Gets the headline of the cash flow statement.</summary>
    public CashFlowSummaryDto? CashFlowStatement { get; init; }

    /// <summary>Gets the notes.</summary>
    public NotesDto? Notes { get; init; }

    /// <summary>Gets the deposit package.</summary>
    public StatutoryPackageDto? Package { get; init; }

    /// <summary>Gets the generated documents.</summary>
    public IReadOnlyList<StatutoryArtifactDto> Artifacts { get; init; } = [];

    /// <summary>Gets the reference of the filing.</summary>
    public string? FilingReference { get; init; }
}
