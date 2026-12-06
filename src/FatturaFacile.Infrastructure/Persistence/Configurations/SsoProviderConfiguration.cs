// <copyright file="SsoProviderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="SsoProvider"/> (table "sso_providers").
/// </summary>
public sealed class SsoProviderConfiguration : IEntityTypeConfiguration<SsoProvider>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SsoProvider> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sso_providers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(p => p.Issuer).HasMaxLength(500).IsRequired();
        _ = builder.Property(p => p.AuthorizationEndpoint).HasMaxLength(1000);
        _ = builder.Property(p => p.TokenEndpoint).HasMaxLength(1000);
        _ = builder.Property(p => p.JwksUri).HasMaxLength(1000);
        _ = builder.Property(p => p.EndSessionEndpoint).HasMaxLength(1000);
        _ = builder.Property(p => p.PostLogoutRedirectUri).HasMaxLength(1000);
        _ = builder.Property(p => p.RedirectUri).HasMaxLength(1000).IsRequired();
        _ = builder.Property(p => p.ClientId).HasMaxLength(255).IsRequired();
        _ = builder.Property(p => p.ClientSecretProtected).HasColumnName("client_secret");
        _ = builder.Property(p => p.Scopes).HasMaxLength(500).IsRequired();
        _ = builder.Property(p => p.TokenEndpointAuthMethod).HasMaxLength(50).IsRequired();
        _ = builder.Property(p => p.RoleClaim).HasMaxLength(255);
        _ = builder.Property(p => p.RoleMappingJson).HasColumnName("role_mapping");
        _ = builder.Property(p => p.DefaultRole).HasMaxLength(50);
        _ = builder.Property(p => p.SyncRoleOnLogin);
        _ = builder.Property(p => p.JitProvisioning);
        _ = builder.Property(p => p.Enabled);
        _ = builder.Property(p => p.DiscoveredAt);
        _ = builder.Ignore(p => p.AllowedEmailDomains);
        _ = builder.Property<List<string>>("_allowedEmailDomains")
            .HasColumnName("allowed_email_domains")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => p.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
