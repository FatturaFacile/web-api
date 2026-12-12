// <copyright file="ScannerProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Wms;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ScannerProfile"/> to "wms_scanner_profiles".
/// </summary>
public sealed class ScannerProfileConfiguration : IEntityTypeConfiguration<ScannerProfile>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<ScannerProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("wms_scanner_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.Code).HasMaxLength(ScannerProfile.CodeMaxLength).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(ScannerProfile.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.VendorDriver).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(ScannerProfile.DescriptionMaxLength);
        _ = builder.Property(e => e.ConfigJson).HasColumnName("config");
        _ = builder.Property(e => e.SymbologiesJson).HasColumnName("symbologies");
        _ = builder.Property(e => e.FeedbackRulesJson).HasColumnName("feedback_rules");
        _ = builder.Property(e => e.WedgeJson).HasColumnName("wedge");
        _ = builder.Property(e => e.ConflictPolicy).HasMaxLength(30);
        _ = builder.Property(e => e.IsDefault);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code });
        _ = builder.HasIndex(e => new { e.TenantId, e.VendorDriver });
        _ = builder.HasIndex(e => e.CompanyId);
    }
}
