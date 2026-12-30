// <copyright file="PayrollCollectiveAgreementLevel.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A level of a collective labour agreement with its monthly minimum wage.</summary>
public sealed class PayrollCollectiveAgreementLevel : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the agreement.</summary>
    public Guid AgreementId { get; set; }

    /// <summary>Gets or sets the level code, unique inside the agreement.</summary>
    public string Level { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the monthly minimum wage.</summary>
    public decimal MonthlyMinimum { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
