// <copyright file="OaiStoreEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OaiStoreEvent"/> to "oai_store_events".</summary>
public sealed class OaiStoreEventConfiguration : IEntityTypeConfiguration<OaiStoreEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OaiStoreEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("oai_store_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.RemoteId).HasMaxLength(100);
        _ = builder.Property(e => e.FiscalId).HasMaxLength(40);
        _ = builder.Property(e => e.StoreId).HasMaxLength(80).IsRequired();
        _ = builder.Property(e => e.PemSerial).HasMaxLength(80);
        _ = builder.Property(e => e.Action).HasMaxLength(40).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.StoreId, e.OccurredAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.RemoteId }).IsUnique();
    }
}
