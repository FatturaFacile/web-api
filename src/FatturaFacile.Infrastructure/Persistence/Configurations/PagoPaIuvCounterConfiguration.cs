// <copyright file="PagoPaIuvCounterConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PagoPaIuvCounter"/> to the Laravel table "pagopa_iuv_counters": one counter per tenant.
/// </summary>
public sealed class PagoPaIuvCounterConfiguration : IEntityTypeConfiguration<PagoPaIuvCounter>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PagoPaIuvCounter> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pagopa_iuv_counters");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.LastSequence);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TenantId).IsUnique();
    }
}
