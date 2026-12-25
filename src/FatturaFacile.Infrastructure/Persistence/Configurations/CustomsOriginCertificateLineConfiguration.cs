// <copyright file="CustomsOriginCertificateLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CustomsOriginCertificateLine"/> to the customs_origin_certificate_lines table.</summary>
public sealed class CustomsOriginCertificateLineConfiguration : IEntityTypeConfiguration<CustomsOriginCertificateLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CustomsOriginCertificateLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("customs_origin_certificate_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CertificateId);
        _ = builder.Property(e => e.LineNumber);
        _ = builder.Property(e => e.InvoiceItemId);
        _ = builder.Property(e => e.Description).HasMaxLength(1000).IsRequired();
        _ = builder.Property(e => e.HsCode).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.OriginCriterion).HasMaxLength(1).IsRequired();
        _ = builder.Property(e => e.OriginCriterionDetail).HasMaxLength(120);
        _ = builder.Property(e => e.CountryOfOrigin).HasMaxLength(2);
        _ = builder.Property(e => e.Quantity).HasPrecision(15, 4);
        _ = builder.Property(e => e.Unit).HasMaxLength(20);
        _ = builder.Property(e => e.GrossWeightKg).HasPrecision(12, 3);
        _ = builder.Property(e => e.Value).HasPrecision(15, 2);
        _ = builder.HasOne<CustomsOriginCertificate>().WithMany().HasForeignKey(e => e.CertificateId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.CertificateId, e.LineNumber });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
