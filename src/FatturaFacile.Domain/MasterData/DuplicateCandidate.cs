// <copyright file="DuplicateCandidate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.MasterData;

/// <summary>A possible duplicate waiting for, or carrying, the decision of a reviewer.</summary>
public sealed class DuplicateCandidate : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; set; }

    /// <summary>Gets or sets the stored partner that is duplicated.</summary>
    public Guid ExistingPartnerId { get; set; }

    /// <summary>Gets or sets the other stored partner, if the duplicate was saved.</summary>
    public Guid? OtherPartnerId { get; set; }

    /// <summary>Gets or sets the key fields of the incoming record (JSON).</summary>
    public string IncomingPayload { get; set; } = "{}";

    /// <summary>Gets or sets the similarity, 0 to 100.</summary>
    public int SimilarityScore { get; set; }

    /// <summary>Gets or sets the match reasons (JSON array).</summary>
    public string MatchReasons { get; set; } = "[]";

    /// <summary>Gets or sets the origin.</summary>
    public string Source { get; set; } = MdmVocabulary.BatchScan;

    /// <summary>Gets or sets the decision.</summary>
    public string ResolutionAction { get; set; } = MdmVocabulary.Pending;

    /// <summary>Gets or sets who decided.</summary>
    public Guid? ResolvedByUserId { get; set; }

    /// <summary>Gets or sets when the decision was taken (UTC).</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets the identity of the finding, so it is stored once.</summary>
    public string Fingerprint { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
