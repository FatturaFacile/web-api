// <copyright file="CommunicationChannelSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Communication;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CommunicationChannelSetting"/> to "communication_channels".</summary>
public sealed class CommunicationChannelSettingConfiguration : IEntityTypeConfiguration<CommunicationChannelSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CommunicationChannelSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("communication_channels");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Channel).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Driver).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.IsEnabled);
        _ = builder.Property(e => e.ProtectedCredentials).HasColumnName("credentials");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Channel }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
