// <copyright file="PagoPaIuvSequenceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PagoPaEbillHub;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PagoPaIuvSequence"/> to the pagopa_iuv_sequences table.</summary>
public sealed class PagoPaIuvSequenceConfiguration : IEntityTypeConfiguration<PagoPaIuvSequence>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PagoPaIuvSequence> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("pagopa_iuv_sequences");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ConfigId);
        _ = builder.Property(e => e.LastSequence);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PagoPaIntermediaryConfig>().WithMany().HasForeignKey(e => e.ConfigId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.ConfigId).IsUnique();
    }
}
