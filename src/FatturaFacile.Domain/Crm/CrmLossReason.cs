// <copyright file="CrmLossReason.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A reason of the loss questionnaire (table "crm_loss_reasons").</summary>
public sealed class CrmLossReason : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the translations.</summary>
    public string? Translations { get; set; }

    /// <summary>Gets or sets a value indicating whether the record has the "requires competitor" flag.</summary>
    public bool RequiresCompetitor { get; set; }

    /// <summary>Gets or sets the sequence.</summary>
    public int Sequence { get; set; } = 10;

    /// <summary>Gets or sets a value indicating whether the record has the "is active" flag.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
