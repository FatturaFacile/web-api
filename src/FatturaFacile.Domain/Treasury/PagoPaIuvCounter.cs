// <copyright file="PagoPaIuvCounter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Treasury;

/// <summary>
/// The per-tenant progressive number the IUV of the pagoPA notices is built from, table "pagopa_iuv_counters".
/// </summary>
public sealed class PagoPaIuvCounter : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The largest progressive number an IUV holds (11 digits).</summary>
    public const long MaxSequence = 99_999_999_999;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the last progressive number taken.
    /// </summary>
    public long LastSequence { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Takes the next progressive number.
    /// </summary>
    /// <returns>The number.</returns>
    public long TakeNext() => ++LastSequence;
}
