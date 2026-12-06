// <copyright file="ScimTokenConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="ScimToken"/> (table "scim_tokens").
/// </summary>
public sealed class ScimTokenConfiguration : IEntityTypeConfiguration<ScimToken>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ScimToken> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("scim_tokens");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(t => t.TenantId);
        _ = builder.Property(t => t.TokenHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(t => t.TokenHint).HasMaxLength(16).IsRequired();
        _ = builder.Property(t => t.ExpiresAt);
        _ = builder.Property(t => t.LastUsedAt);
        _ = builder.Property(t => t.RevokedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(t => t.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(t => t.TokenHash).IsUnique();
        _ = builder.HasIndex(t => t.TenantId);
    }
}
