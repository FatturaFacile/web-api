// <copyright file="AdrDriverCertificateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AdrDriverCertificate"/>.</summary>
public sealed class AdrDriverCertificateConfiguration : IEntityTypeConfiguration<AdrDriverCertificate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AdrDriverCertificate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adr_driver_certificates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.DriverName).HasMaxLength(160).IsRequired();
        _ = builder.Property(e => e.CfpAdrNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.CfpAdrClasses);
        _ = builder.Property(e => e.CfpAdrExpiryDate);
        _ = builder.HasIndex(e => new { e.TenantId, e.CfpAdrExpiryDate });
    }
}
