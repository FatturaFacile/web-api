// <copyright file="EcommerceChannelConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EcommerceChannel"/> to the Laravel table "ecommerce_channels".
/// </summary>
public sealed class EcommerceChannelConfiguration : IEntityTypeConfiguration<EcommerceChannel>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EcommerceChannel> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ecommerce_channels");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(EcommerceChannel.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Driver).HasMaxLength(EcommerceChannel.DriverMaxLength).IsRequired();
        _ = builder.Property(e => e.ApiUrl).HasMaxLength(EcommerceChannel.ApiUrlMaxLength);
        _ = builder.Property(e => e.ProtectedCredentials).HasColumnName("credentials").IsRequired();
        _ = builder.Property(e => e.ProtectedWebhookSecret).HasColumnName("webhook_secret");
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.SyncStockEnabled);
        _ = builder.Property(e => e.SyncOrdersEnabled);
        _ = builder.Property(e => e.LastSyncAt);
        _ = builder.Property(e => e.SettingsJson).HasColumnName("settings");
        _ = builder.Property(e => e.LastSyncSummaryJson).HasColumnName("last_sync_summary");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Name }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
    }
}
