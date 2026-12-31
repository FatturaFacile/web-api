// <copyright file="AssociationMemberSocialRoleConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationMemberSocialRole"/> to the assoc_member_social_roles table.
/// </summary>
public sealed class AssociationMemberSocialRoleConfiguration : IEntityTypeConfiguration<AssociationMemberSocialRole>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMemberSocialRole> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_member_social_roles");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Notes).HasMaxLength(500);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationSocialRole>().WithMany().HasForeignKey(e => e.SocialRoleId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.MemberId, e.ValidFrom });
        _ = builder.HasIndex(e => e.SocialRoleId);
    }
}
