// <copyright file="PagoPaIuvSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PagoPaEbillHub;

/// <summary>The last progressive number of the payment identifiers of a configuration ("pagopa_iuv_sequences").</summary>
public sealed class PagoPaIuvSequence : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the configuration.</summary>
    public Guid ConfigId { get; set; }

    /// <summary>Gets or sets the last number given out.</summary>
    public long LastSequence { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
