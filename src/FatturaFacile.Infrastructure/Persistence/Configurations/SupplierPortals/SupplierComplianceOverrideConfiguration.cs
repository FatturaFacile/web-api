// <copyright file="SupplierComplianceOverrideConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierComplianceOverride"/> to "sp_compliance_overrides".</summary>
public sealed class SupplierComplianceOverrideConfiguration : IEntityTypeConfiguration<SupplierComplianceOverride>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierComplianceOverride> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_compliance_overrides");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.Scope).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Reason).HasMaxLength(2000).IsRequired();
        _ = builder.Property(e => e.GrantedBy);
        _ = builder.Property(e => e.GrantedAt);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.Property(e => e.RevokedBy);
        _ = builder.Property(e => e.RevokeReason).HasMaxLength(2000);
        _ = builder.Property(e => e.UseCount);
        _ = builder.Property(e => e.LastUsedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
