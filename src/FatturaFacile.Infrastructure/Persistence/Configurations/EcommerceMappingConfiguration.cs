// <copyright file="EcommerceMappingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EcommerceMapping"/> to the Laravel table "ecommerce_mappings".
/// </summary>
public sealed class EcommerceMappingConfiguration : IEntityTypeConfiguration<EcommerceMapping>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EcommerceMapping> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ecommerce_mappings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ChannelId);
        _ = builder.Property(e => e.EntityType).HasMaxLength(EcommerceMapping.EntityTypeMaxLength).IsRequired();
        _ = builder.Property(e => e.LocalId);
        _ = builder.Property(e => e.RemoteId).HasMaxLength(EcommerceMapping.RemoteIdMaxLength).IsRequired();
        _ = builder.Property(e => e.RemoteSku).HasMaxLength(EcommerceMapping.RemoteIdMaxLength);
        _ = builder.Property(e => e.ExtraDataJson).HasColumnName("extra_data");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<EcommerceChannel>().WithMany().HasForeignKey(e => e.ChannelId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ChannelId, e.EntityType, e.RemoteId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.ChannelId, e.EntityType, e.LocalId });
        _ = builder.HasIndex(e => new { e.ChannelId, e.RemoteSku });
    }
}
