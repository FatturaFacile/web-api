// <copyright file="SupplierRiskProfileConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierRiskProfile"/> to "sp_risk_profiles".</summary>
public sealed class SupplierRiskProfileConfiguration : IEntityTypeConfiguration<SupplierRiskProfile>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierRiskProfile> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_risk_profiles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.Level).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Score);
        _ = builder.Property(e => e.Reasons).IsRequired();
        _ = builder.Property(e => e.EvaluatedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
