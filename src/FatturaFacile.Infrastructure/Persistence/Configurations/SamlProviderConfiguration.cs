// <copyright file="SamlProviderConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="SamlProvider"/> (table "saml_providers").
/// </summary>
public sealed class SamlProviderConfiguration : IEntityTypeConfiguration<SamlProvider>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SamlProvider> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("saml_providers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(p => p.TenantId);
        _ = builder.Property(p => p.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(p => p.IdpEntityId).HasMaxLength(500).IsRequired();
        _ = builder.Property(p => p.IdpSsoUrl).HasMaxLength(1000).IsRequired();
        _ = builder.Property(p => p.IdpSloUrl).HasMaxLength(1000);
        _ = builder.Property(p => p.IdpMetadataUrl).HasMaxLength(1000);
        _ = builder.Property(p => p.MetadataRefreshedAt);
        _ = builder.Property(p => p.EmailAttribute).HasMaxLength(255);
        _ = builder.Property(p => p.NameAttribute).HasMaxLength(255);
        _ = builder.Property(p => p.RoleAttribute).HasMaxLength(255);
        _ = builder.Property(p => p.RoleMappingJson).HasColumnName("role_mapping");
        _ = builder.Property(p => p.DefaultRole).HasMaxLength(50);
        _ = builder.Property(p => p.SyncRoleOnLogin);
        _ = builder.Property(p => p.JitProvisioning);
        _ = builder.Property(p => p.SpPrivateKeyProtected).HasColumnName("sp_private_key");
        _ = builder.Property(p => p.SpCertificate);
        _ = builder.Property(p => p.Enabled);
        _ = builder.Ignore(p => p.IdpCertificates);
        _ = builder.Ignore(p => p.AllowedEmailDomains);
        _ = builder.Property<List<string>>("_idpCertificates")
            .HasColumnName("idp_certificates")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.Property<List<string>>("_allowedEmailDomains")
            .HasColumnName("allowed_email_domains")
            .HasConversion(JsonColumnConversions.StringListConverter, JsonColumnConversions.StringListComparer);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(p => p.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(p => p.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
