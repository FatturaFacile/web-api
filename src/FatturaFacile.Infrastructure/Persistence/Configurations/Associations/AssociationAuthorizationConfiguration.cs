// <copyright file="AssociationAuthorizationConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationAuthorization"/> to the assoc_authorizations table.
/// </summary>
public sealed class AssociationAuthorizationConfiguration : IEntityTypeConfiguration<AssociationAuthorization>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationAuthorization> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_authorizations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Body).IsRequired();
        _ = builder.Property(e => e.BodyHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.SignedIp).HasMaxLength(45);
        _ = builder.Property(e => e.SignedUserAgent).HasMaxLength(500);
        _ = builder.Property(e => e.SignedNameProtected).HasColumnName("signed_name");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MinorMemberId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationGuardianship>().WithMany().HasForeignKey(e => e.GuardianshipId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.MinorMemberId);
    }
}
