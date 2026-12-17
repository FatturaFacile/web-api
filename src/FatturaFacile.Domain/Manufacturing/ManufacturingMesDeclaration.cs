// <copyright file="ManufacturingMesDeclaration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>Good and scrapped pieces declared on a MES phase.</summary>
public sealed class ManufacturingMesDeclaration : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the phase.</summary>
    public Guid PhaseId { get; set; }

    /// <summary>Gets or sets the operator.</summary>
    public Guid? OperatorId { get; set; }

    /// <summary>Gets or sets the good pieces.</summary>
    public decimal GoodQuantity { get; set; }

    /// <summary>Gets or sets the scrapped pieces.</summary>
    public decimal ScrapQuantity { get; set; }

    /// <summary>Gets or sets why the pieces were scrapped.</summary>
    public MesDefectReason? DefectReason { get; set; }

    /// <summary>Gets or sets the note on the scrap.</summary>
    public string? Note { get; set; }

    /// <summary>Gets or sets the instant of the declaration.</summary>
    public DateTime DeclaredAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
