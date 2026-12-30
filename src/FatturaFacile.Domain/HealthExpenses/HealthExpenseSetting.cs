// <copyright file="HealthExpenseSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HealthExpenses;

/// <summary>The Sistema Tessera Sanitaria settings of a tenant.</summary>
public sealed class HealthExpenseSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets a value indicating whether documents can be flagged.</summary>
    public bool IsEnabled { get; set; }

    /// <summary>Gets or sets the kind of subject, one of <see cref="HealthExpenseSubjectTypes"/>.</summary>
    public string SubjectType { get; set; } = HealthExpenseSubjectTypes.Professional;

    /// <summary>Gets or sets the protected fiscal code of the owner; never returned.</summary>
    public string? OwnerFiscalCodeProtected { get; set; }

    /// <summary>Gets or sets the region code.</summary>
    public string? RegionCode { get; set; }

    /// <summary>Gets or sets the local health authority code.</summary>
    public string? AslCode { get; set; }

    /// <summary>Gets or sets the structure code.</summary>
    public string? SsaCode { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
