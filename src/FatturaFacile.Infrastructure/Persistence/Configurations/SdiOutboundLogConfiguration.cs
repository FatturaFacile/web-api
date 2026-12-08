// <copyright file="SdiOutboundLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SdiOutboundLog"/> to the Laravel table "ei_outbound_logs".
/// </summary>
public sealed class SdiOutboundLogConfiguration : IEntityTypeConfiguration<SdiOutboundLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SdiOutboundLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ei_outbound_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.Provider).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Action).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SdiUuid).HasMaxLength(64);
        _ = builder.Property(e => e.FileName).HasMaxLength(255);
        _ = builder.Property(e => e.Response);
        _ = builder.Property(e => e.Error);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.InvoiceId, e.CreatedAt });
    }
}
