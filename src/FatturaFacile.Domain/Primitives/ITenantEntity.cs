// <copyright file="ITenantEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Primitives;

/// <summary>
/// Entity owned by a tenant (column "tenant_id"). The tenant query filter shows only the rows of the active
/// tenant, and the tenant stamping rule fills <see cref="TenantId"/> on creation (Laravel "BelongsToTenant").
/// </summary>
/// <remarks>
/// Without an active tenant no row is visible. Entities that also expose shared rows with a <see langword="null"/>
/// tenant implement <see cref="IGlobalRecordEntity"/>.
/// </remarks>
public interface ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant, or <see langword="null"/> for a global record.
    /// </summary>
    public Guid? TenantId { get; }

    /// <summary>
    /// Assigns the owning tenant.
    /// </summary>
    /// <param name="tenantId">The tenant, or <see langword="null"/> to make the record global.</param>
    public void AssignTenant(Guid? tenantId);
}
