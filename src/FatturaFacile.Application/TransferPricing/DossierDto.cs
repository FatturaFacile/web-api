// <copyright file="DossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A benefit test dossier.</summary>
public sealed record DossierDto
{
    /// <summary>Gets the identifier; <see langword="null"/> for a preview that is not stored.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the run.</summary>
    public Guid? RunId { get; init; }

    /// <summary>Gets the code of the run.</summary>
    public string? RunCode { get; init; }

    /// <summary>Gets the fiscal year.</summary>
    public int FiscalYear { get; init; }

    /// <summary>Gets the scope.</summary>
    public string Scope { get; init; } = string.Empty;

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the Italian country file.</summary>
    public DossierItalianFile ItCountryFile { get; init; } = null!;

    /// <summary>Gets the Swiss dossier.</summary>
    public DossierSwissFile ChEstvDossier { get; init; } = null!;

    /// <summary>Gets the cost base reconciliation.</summary>
    public IReadOnlyList<DossierReconciliation> CostBaseReconciliation { get; init; } = [];

    /// <summary>Gets the evidence.</summary>
    public DossierEvidence BenefitTestEvidence { get; init; } = null!;

    /// <summary>Gets the SHA-256 of the dossiers.</summary>
    public string Checksum { get; init; } = string.Empty;

    /// <summary>Gets when the content was generated.</summary>
    public DateTime GeneratedAt { get; init; }

    /// <summary>Gets who verified it.</summary>
    public Guid? VerifiedBy { get; init; }

    /// <summary>Gets when it was verified.</summary>
    public DateTime? VerifiedAt { get; init; }

    /// <summary>Gets the note of the verification.</summary>
    public string? VerificationNote { get; init; }

    /// <summary>Gets when it was locked.</summary>
    public DateTime? LockedAt { get; init; }
}
