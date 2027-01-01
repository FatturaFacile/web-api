// <copyright file="SupplierOriginStatusConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierCatalogs;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierCatalogs;

/// <summary>
/// Mapping of <see cref="SupplierOriginStatus"/>.
/// </summary>
public sealed class SupplierOriginStatusConfiguration : IEntityTypeConfiguration<SupplierOriginStatus>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierOriginStatus> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sc_origin_statuses");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OriginCountry).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.PreferentialStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.AgreementCode).HasMaxLength(60);
        _ = builder.Property(e => e.HsCode).HasMaxLength(12);
        _ = builder.Property(e => e.DutyRatePercent).HasPrecision(6, 3);
        _ = builder.Property(e => e.PreferentialDutyRatePercent).HasPrecision(6, 3);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
