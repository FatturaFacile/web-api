// <copyright file="ViesUidValidationLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiCountryTaxEngine;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ViesUidValidationLog"/> to the vies_uid_validation_logs table.</summary>
public sealed class ViesUidValidationLogConfiguration : IEntityTypeConfiguration<ViesUidValidationLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ViesUidValidationLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("vies_uid_validation_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.VatNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.RegistryType).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.IsValid);
        _ = builder.Property(e => e.Source).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.ValidatedAt);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.CountryCode, e.VatNumber });
    }
}
