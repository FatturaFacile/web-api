// <copyright file="CreditScore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CreditManagement;

/// <summary>The score of a customer on a day, the Laravel table "credit_scores".</summary>
public sealed class CreditScore : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the scored customer.</summary>
    public Guid CustomerId { get; set; }

    /// <summary>Gets or sets the weighted score, from 0 to 100.</summary>
    public decimal Score { get; set; }

    /// <summary>Gets or sets the band the score fell in.</summary>
    public Guid? RatingBandId { get; set; }

    /// <summary>Gets or sets the rating at the time of the scoring.</summary>
    public string Rating { get; set; } = string.Empty;

    /// <summary>Gets or sets the risk level at the time of the scoring.</summary>
    public string RiskLevel { get; set; } = string.Empty;

    /// <summary>Gets or sets the factor by factor breakdown, as a JSON array.</summary>
    public string Breakdown { get; set; } = "[]";

    /// <summary>Gets or sets the day of the scoring.</summary>
    public DateOnly ScoredOn { get; set; }

    /// <summary>Gets or sets the user who ran the scoring.</summary>
    public Guid? ScoredBy { get; set; }

    /// <summary>Gets or sets the notes of the analyst.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
