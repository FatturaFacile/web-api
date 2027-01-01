// <copyright file="SupplierMagicLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierMagicLink"/> to "sp_magic_links".</summary>
public sealed class SupplierMagicLinkConfiguration : IEntityTypeConfiguration<SupplierMagicLink>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierMagicLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_magic_links");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.Purpose).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SubjectId);
        _ = builder.Property(e => e.SentTo).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.TokenHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.RedeemedAt).IsConcurrencyToken();
        _ = builder.Property(e => e.RevokedAt).IsConcurrencyToken();
        _ = builder.HasIndex(e => e.TokenHash).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
