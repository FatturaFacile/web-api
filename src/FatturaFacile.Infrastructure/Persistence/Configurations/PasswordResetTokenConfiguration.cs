// <copyright file="PasswordResetTokenConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="PasswordResetToken"/> (table "password_reset_tokens").
/// </summary>
public sealed class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetToken>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("password_reset_tokens");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(t => t.UserId).IsRequired();
        _ = builder.Property(t => t.TokenHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(t => t.ExpiresAt);
        _ = builder.Property(t => t.UsedAt);
        _ = builder.Property(t => t.CreatedIp).HasMaxLength(64);
        _ = builder.Property(t => t.CreatedUserAgent).HasMaxLength(1000);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => t.TokenHash).IsUnique();
        _ = builder.HasIndex(t => t.UserId);
    }
}
