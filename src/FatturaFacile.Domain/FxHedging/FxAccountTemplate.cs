// <copyright file="FxAccountTemplate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.FxHedging;

/// <summary>
/// The suggested ledger account of a posting role for a jurisdiction (OIC 32 or Swiss GAAP FER 27), the Laravel table
/// "fxh_account_templates". Rows without a tenant are the read-only baseline.
/// </summary>
public sealed class FxAccountTemplate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Gets the owning tenant, or <see langword="null"/> for the baseline.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the jurisdiction, IT or CH.</summary>
    public string Jurisdiction { get; set; } = FxHedgingDefaults.Italy;

    /// <summary>Gets or sets the posting role, one of <see cref="FxAccountRoles"/>.</summary>
    public string Role { get; set; } = string.Empty;

    /// <summary>Gets or sets the line of the statements the role feeds.</summary>
    public string StatementReference { get; set; } = string.Empty;

    /// <summary>Gets or sets the suggested account code.</summary>
    public string SuggestedCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the translation key of the role label.</summary>
    public string LabelKey { get; set; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
