// <copyright file="SupplierPortalUserConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierPortalUser"/> to "sp_portal_users".</summary>
public sealed class SupplierPortalUserConfiguration : IEntityTypeConfiguration<SupplierPortalUser>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierPortalUser> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_portal_users");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Email).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.NormalizedEmail).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.OrgRole).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Locale).HasMaxLength(5);
        _ = builder.Property(e => e.InvitedAt);
        _ = builder.Property(e => e.SuspendedAt);
        _ = builder.Property(e => e.LastLoginAt);
        _ = builder.Property(e => e.LastLoginIp).HasMaxLength(64);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasIndex(e => e.NormalizedEmail);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
