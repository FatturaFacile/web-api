// <copyright file="PpeInspectionLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PpeInspectionLog"/> to the Laravel table "adv_ppe_inspection_logs".
/// </summary>
public sealed class PpeInspectionLogConfiguration : IEntityTypeConfiguration<PpeInspectionLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PpeInspectionLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_ppe_inspection_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PpeAssetId);
        _ = builder.Property(e => e.InspectionType).HasMaxLength(InspectionTypes.MaxLength).IsRequired();
        _ = builder.Property(e => e.Outcome).HasMaxLength(InspectionOutcomes.MaxLength).IsRequired();
        _ = builder.Property(e => e.InspectedOn);
        _ = builder.Property(e => e.InspectorName).HasMaxLength(PpeInspectionLog.InspectorNameMaxLength);
        _ = builder.Property(e => e.InspectorLicenseNumber).HasMaxLength(PpeInspectionLog.LicenseNumberMaxLength);
        _ = builder.Property(e => e.Signature);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.Checklist).HasSnakeCaseJsonConversion().IsRequired();
        _ = builder.Property(e => e.NextDueDate);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PpeAsset>().WithMany().HasForeignKey(e => e.PpeAssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PpeAssetId, e.InspectedOn });
    }
}
