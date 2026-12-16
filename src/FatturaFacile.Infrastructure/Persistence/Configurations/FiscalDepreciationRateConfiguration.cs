// <copyright file="FiscalDepreciationRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FiscalDepreciationRate"/> to the Laravel table "eam_fiscal_depreciation_rates".</summary>
public sealed class FiscalDepreciationRateConfiguration : IEntityTypeConfiguration<FiscalDepreciationRate>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FiscalDepreciationRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_fiscal_depreciation_rates");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(5).IsRequired();
        _ = builder.Property(e => e.RegimeCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SectorCode).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SectorName).HasMaxLength(180).IsRequired();
        _ = builder.Property(e => e.CategoryCode).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.CategoryName).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.DecliningRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.LinearRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.FirstYearHalfRate);
        _ = builder.Property(e => e.ImmediateExpensingAllowed);
        _ = builder.Property(e => e.ImmediateExpensingThreshold).HasPrecision(15, 2);
        _ = builder.Property(e => e.LegalReference).HasMaxLength(255);
        _ = builder.Property(e => e.TranslationsJson);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Jurisdiction, e.SectorCode });
        _ = builder.HasIndex(e => new { e.Jurisdiction, e.SectorCode, e.IsActive });
        _ = builder.HasIndex(e => e.CategoryCode);
    }
}
