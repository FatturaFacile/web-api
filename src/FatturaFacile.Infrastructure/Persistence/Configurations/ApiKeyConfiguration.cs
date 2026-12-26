// <copyright file="ApiKeyConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Integrations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ApiKey"/>; the token hash is unique.</summary>
public sealed class ApiKeyConfiguration : IEntityTypeConfiguration<ApiKey>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ApiKey> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);

        _ = builder.ToTable("api_keys");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Prefix).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.KeyHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Scopes).HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.LastUsedAt);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.HasIndex(e => e.KeyHash).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.CreatedAt });

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
