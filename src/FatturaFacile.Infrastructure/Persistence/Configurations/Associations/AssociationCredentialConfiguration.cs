// <copyright file="AssociationCredentialConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationCredential"/> to the assoc_credentials table.
/// </summary>
public sealed class AssociationCredentialConfiguration : IEntityTypeConfiguration<AssociationCredential>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationCredential> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_credentials");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Kind).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.PublicId).HasMaxLength(64);
        _ = builder.Property(e => e.LookupHash).HasMaxLength(64);
        _ = builder.Property(e => e.RevokedReason).HasMaxLength(255);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PublicId).IsUnique();
        _ = builder.HasIndex(e => e.LookupHash).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.MemberId });
    }
}
