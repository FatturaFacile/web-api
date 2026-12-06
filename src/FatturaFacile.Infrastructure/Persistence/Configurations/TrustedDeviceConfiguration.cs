// <copyright file="TrustedDeviceConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="TrustedDevice"/> (table "trusted_devices").
/// </summary>
public sealed class TrustedDeviceConfiguration : IEntityTypeConfiguration<TrustedDevice>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TrustedDevice> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("trusted_devices");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(d => d.UserId).IsRequired();
        _ = builder.Property(d => d.TokenHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(d => d.Label).HasMaxLength(TrustedDevice.LabelMaxLength);
        _ = builder.Property(d => d.IpAddress).HasMaxLength(64);
        _ = builder.Property(d => d.LastUsedAt);
        _ = builder.Property(d => d.ExpiresAt);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(d => d.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => d.TokenHash).IsUnique();
        _ = builder.HasIndex(d => d.UserId);
    }
}
