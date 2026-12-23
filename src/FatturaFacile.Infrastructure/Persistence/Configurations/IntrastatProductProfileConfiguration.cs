// <copyright file="IntrastatProductProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="IntrastatProductProfile"/> to the intrastat_product_profiles table.</summary>
public sealed class IntrastatProductProfileConfiguration : IEntityTypeConfiguration<IntrastatProductProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IntrastatProductProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("intrastat_product_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ProductId);
        _ = builder.Property(e => e.SupplyKind).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Cn8Code).HasMaxLength(8);
        _ = builder.Property(e => e.NetMassKg).HasPrecision(18, 4);
        _ = builder.Property(e => e.SupplementaryUnitsPerUnit).HasPrecision(18, 4);
        _ = builder.Property(e => e.ServiceCode).HasMaxLength(6);
        _ = builder.Property(e => e.OriginCountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.OriginProvinceCode).HasMaxLength(2);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProductId });
    }
}
