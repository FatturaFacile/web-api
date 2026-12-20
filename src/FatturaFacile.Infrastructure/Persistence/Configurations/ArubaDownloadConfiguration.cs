// <copyright file="ArubaDownloadConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ArubaDownload"/> to the aruba_downloads table.</summary>
public sealed class ArubaDownloadConfiguration : IEntityTypeConfiguration<ArubaDownload>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ArubaDownload> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("aruba_downloads");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Direction).HasMaxLength(3);
        _ = builder.Property(e => e.InvoiceIds).HasConversion(ArubaJsonConversions.GuidListConverter, ArubaJsonConversions.GuidListComparer);
        _ = builder.Property(e => e.Types).HasConversion(ArubaJsonConversions.StringListConverter, ArubaJsonConversions.StringListComparer);
        _ = builder.Property(e => e.JobId).HasMaxLength(190);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.StoragePath).HasMaxLength(500);
        _ = builder.Property(e => e.Error).HasMaxLength(500);
        _ = builder.Property(e => e.RequestedAt);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
