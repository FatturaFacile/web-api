// <copyright file="SdiInboundLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sdi;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SdiInboundLog"/> to the Laravel table "ei_inbound_logs".
/// </summary>
public sealed class SdiInboundLogConfiguration : IEntityTypeConfiguration<SdiInboundLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SdiInboundLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ei_inbound_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.Provider).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.EventType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SdiUuid).HasMaxLength(64);
        _ = builder.Property(e => e.Fingerprint).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Payload)
            .HasConversion(JsonColumnConversions.JsonMapConverter, JsonColumnConversions.JsonMapComparer);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Error);
        _ = builder.Property(e => e.ProcessedAt);
        _ = builder.Property(e => e.SourceReference).HasMaxLength(255);
        _ = builder.Property(e => e.RawContent);
        _ = builder.Property(e => e.SignatureVerified);
        _ = builder.Property(e => e.Attempts);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.Fingerprint).IsUnique();
        _ = builder.HasIndex(e => e.SdiUuid);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.InvoiceId, e.CreatedAt });
    }
}
