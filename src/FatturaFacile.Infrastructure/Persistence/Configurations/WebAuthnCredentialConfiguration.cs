// <copyright file="WebAuthnCredentialConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Iam;
using FatturaFacile.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// EF Core mapping of <see cref="WebAuthnCredential"/> (table "webauthn_credentials").
/// </summary>
public sealed class WebAuthnCredentialConfiguration : IEntityTypeConfiguration<WebAuthnCredential>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WebAuthnCredential> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("webauthn_credentials");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(c => c.UserId).IsRequired();
        _ = builder.Property(c => c.CredentialId).HasMaxLength(1024).IsRequired();
        _ = builder.Property(c => c.PublicKey).IsRequired();
        _ = builder.Property(c => c.Name).HasMaxLength(WebAuthnCredential.NameMaxLength).IsRequired();
        _ = builder.Property(c => c.SignCount);
        _ = builder.Property(c => c.Aaguid).HasMaxLength(64);
        _ = builder.Property(c => c.LastUsedAt);
        _ = builder.Property(c => c.RevokedAt);
        _ = builder.Ignore(c => c.IsRevoked);
        _ = builder.HasOne<ApplicationUser>().WithMany().HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(c => c.CredentialId).IsUnique();
        _ = builder.HasIndex(c => c.UserId);
    }
}
