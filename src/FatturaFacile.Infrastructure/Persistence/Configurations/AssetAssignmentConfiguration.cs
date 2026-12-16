// <copyright file="AssetAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="AssetAssignment"/> to the Laravel table "eam_asset_assignments".</summary>
public sealed class AssetAssignmentConfiguration : IEntityTypeConfiguration<AssetAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssetAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_asset_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.AssetId).IsRequired();
        _ = builder.Property(e => e.AssignmentNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.AssigneeType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AssigneeId);
        _ = builder.Property(e => e.AssigneeName).HasMaxLength(180).IsRequired();
        _ = builder.Property(e => e.DepartmentId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.LocationId);
        _ = builder.Property(e => e.AssignedAt);
        _ = builder.Property(e => e.ExpectedReturnAt);
        _ = builder.Property(e => e.ReturnedAt);
        _ = builder.Property(e => e.ConditionOnAssignment).HasMaxLength(30);
        _ = builder.Property(e => e.ConditionOnReturn).HasMaxLength(30);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.AssignedBy);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ManagedAsset>().WithMany().HasForeignKey(e => e.AssetId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssignmentNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetId, e.Status });
    }
}
