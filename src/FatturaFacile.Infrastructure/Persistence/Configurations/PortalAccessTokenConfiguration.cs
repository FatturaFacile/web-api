// <copyright file="PortalAccessTokenConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalAccessToken"/> to the Laravel table "portal_access_tokens".
/// </summary>
public sealed class PortalAccessTokenConfiguration : IEntityTypeConfiguration<PortalAccessToken>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalAccessToken> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portal_access_tokens");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId).IsRequired();
        _ = builder.Property(e => e.TokenHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.TokenType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ScopeType).HasMaxLength(255);
        _ = builder.Property(e => e.ScopeId);
        _ = builder.Property(e => e.ExpiresAt);
        _ = builder.Property(e => e.LastAccessedAt);
        _ = builder.Property(e => e.IsSingleUse);
        _ = builder.Property(e => e.UsedAt);
        _ = builder.Property(e => e.RevokedAt);
        _ = builder.Property(e => e.OtpHash).HasMaxLength(64);
        _ = builder.Property(e => e.OtpExpiresAt);
        _ = builder.Property(e => e.OtpAttempts).IsConcurrencyToken();
        _ = builder.Ignore(e => e.OpensCustomerPortal);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TokenHash).IsUnique();
    }
}
