// <copyright file="UserSessionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="UserSession"/> (table "user_sessions").
/// </summary>
public sealed class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("user_sessions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(s => s.UserId).IsRequired();
        _ = builder.Property(s => s.Kind).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.StartedAt);
        _ = builder.Property(s => s.AuthMethod).HasMaxLength(40).IsRequired();
        _ = builder.Property(s => s.IpAddress).HasMaxLength(64);
        _ = builder.Property(s => s.UserAgent).HasMaxLength(1000);
        _ = builder.Property(s => s.LastActivityAt);
        _ = builder.Property(s => s.RevokedAt);
        _ = builder.Property(s => s.RevokedByUserId);
        _ = builder.Property(s => s.RevocationReason).HasMaxLength(40);
        _ = builder.Property(s => s.ClientPlatform).HasMaxLength(40).IsRequired();
        _ = builder.Property(s => s.GeoCountryCode).HasMaxLength(2);
        _ = builder.Property(s => s.GeoCity).HasMaxLength(120);
        _ = builder.Property(s => s.DeviceFingerprint).HasMaxLength(64);
        _ = builder.Ignore(s => s.IsRevoked);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(s => s.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => new { s.UserId, s.RevokedAt });
        _ = builder.HasIndex(s => new { s.TenantId, s.LastActivityAt });
    }
}
