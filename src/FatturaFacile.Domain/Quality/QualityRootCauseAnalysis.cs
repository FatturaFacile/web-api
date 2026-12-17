// <copyright file="QualityRootCauseAnalysis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A root cause analysis (5 Whys, Ishikawa or 8D) of a non-conformity.</summary>
public sealed class QualityRootCauseAnalysis : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the analysed non-conformity.</summary>
    public Guid NonconformityId { get; set; }

    /// <summary>Gets or sets the method.</summary>
    public string Method { get; set; } = QualityVocabulary.FiveWhys;

    /// <summary>Gets or sets the problem statement.</summary>
    public string ProblemStatement { get; set; } = string.Empty;

    /// <summary>Gets or sets the identified root cause.</summary>
    public string? RootCause { get; set; }

    /// <summary>Gets or sets the verification notes.</summary>
    public string? VerificationNotes { get; set; }

    /// <summary>Gets or sets the method specific content as JSON.</summary>
    public string Content { get; set; } = "{}";

    /// <summary>Gets or sets the status: draft or concluded.</summary>
    public string Status { get; set; } = QualityVocabulary.Draft;

    /// <summary>Gets or sets the conclusion instant.</summary>
    public DateTime? ConcludedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
