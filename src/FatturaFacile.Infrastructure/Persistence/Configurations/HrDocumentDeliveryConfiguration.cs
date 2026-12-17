// <copyright file="HrDocumentDeliveryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DocumentDelivery"/>.</summary>
public sealed class HrDocumentDeliveryConfiguration : IEntityTypeConfiguration<DocumentDelivery>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DocumentDelivery> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("hr_document_deliveries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.BatchId);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(48).IsRequired();
        _ = builder.Property(e => e.PeriodYear);
        _ = builder.Property(e => e.PeriodMonth);
        _ = builder.Property(e => e.FilePath).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.FileHashSha256).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.FileSizeBytes);
        _ = builder.Property(e => e.MatchedIdentifierType).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.PublishedAt);
        _ = builder.Property(e => e.ViewedAt);
        _ = builder.Property(e => e.ViewedIp).HasMaxLength(45);
        _ = builder.Property(e => e.ViewedUserAgent).HasMaxLength(500);
        _ = builder.Property(e => e.DownloadedAt);
        _ = builder.Property(e => e.DownloadedIp).HasMaxLength(45);
        _ = builder.Property(e => e.DownloadedUserAgent).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeId });
        _ = builder.HasIndex(e => new { e.TenantId, e.BatchId });
    }
}
