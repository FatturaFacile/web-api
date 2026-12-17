// <copyright file="AuditChecksDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.Compliance;

/// <summary>What an audit looks for.</summary>
public sealed record AuditChecksDto
{
    /// <summary>Gets a value indicating whether the revision is traceable.</summary>
    public bool RevisionLineage { get; init; }

    /// <summary>Gets a value indicating whether drawings are attached.</summary>
    public bool CadDrawingsAttached { get; init; }

    /// <summary>Gets a value indicating whether the technical file is referenced.</summary>
    public bool TechnicalFileRef { get; init; }

    /// <summary>Gets a value indicating whether the change is recorded.</summary>
    public bool AuditTrailRecorded { get; init; }
}
