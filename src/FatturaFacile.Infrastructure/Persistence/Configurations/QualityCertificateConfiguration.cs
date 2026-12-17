// <copyright file="QualityCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityCertificate"/>.</summary>
public sealed class QualityCertificateConfiguration : IEntityTypeConfiguration<QualityCertificate>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<QualityCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_certificates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Number).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.InspectionId);
        _ = builder.Property(e => e.CertificateType).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.FilePath).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.FileSize);
        _ = builder.Property(e => e.DeliveryNoteId);
        _ = builder.Property(e => e.GeneratedBy);
        _ = builder.Property(e => e.GeneratedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Number }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.InspectionId });
    }
}
