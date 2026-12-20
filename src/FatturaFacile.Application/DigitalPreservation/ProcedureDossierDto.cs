// <copyright file="ProcedureDossierDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>A version of the procedure dossier of the company.</summary>
public sealed record ProcedureDossierDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the version.</summary>
    public int Version { get; init; }

    /// <summary>Gets the title.</summary>
    public string Title { get; init; } = string.Empty;

    /// <summary>Gets the description of the organisation.</summary>
    public string OrganisationDescription { get; init; } = string.Empty;

    /// <summary>Gets the responsibilities.</summary>
    public string Responsibilities { get; init; } = string.Empty;

    /// <summary>Gets the description of the process.</summary>
    public string ProcessDescription { get; init; } = string.Empty;

    /// <summary>Gets the technical description.</summary>
    public string TechnicalDescription { get; init; } = string.Empty;

    /// <summary>Gets the security measures.</summary>
    public string SecurityMeasures { get; init; } = string.Empty;

    /// <summary>Gets the policy of the periodic checks.</summary>
    public string PeriodicCheckPolicy { get; init; } = string.Empty;

    /// <summary>Gets the first day the dossier applies.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the state: draft, approved or superseded.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the SHA-256 of the content.</summary>
    public string ContentSha256 { get; init; } = string.Empty;

    /// <summary>Gets who approved the dossier.</summary>
    public Guid? ApprovedBy { get; init; }

    /// <summary>Gets when the dossier was approved.</summary>
    public DateTime? ApprovedAt { get; init; }
}
