// <copyright file="SdiInvoiceMetadataConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SdiInvoiceMetadata"/> to the Laravel table "invoice_sdi_metadata".
/// </summary>
public sealed class SdiInvoiceMetadataConfiguration : IEntityTypeConfiguration<SdiInvoiceMetadata>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SdiInvoiceMetadata> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("invoice_sdi_metadata");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.InvoiceId);
        _ = builder.Property(e => e.TransmissionFormat).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.SdiIdentifier).HasMaxLength(64);
        _ = builder.Property(e => e.SdiStatus).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.FileName).HasMaxLength(255);
        _ = builder.Property(e => e.XmlContent);
        _ = builder.Property(e => e.SentAt);
        _ = builder.Property(e => e.DeliveredAt);
        _ = builder.Property(e => e.TransmissionClaimedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.InvoiceId).IsUnique();
        _ = builder.HasIndex(e => e.SdiIdentifier);
        _ = builder.HasIndex(e => new { e.TenantId, e.SdiStatus });
    }
}
