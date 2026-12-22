// <copyright file="AssociationMembershipConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationMembership"/> to the assoc_memberships table.
/// </summary>
public sealed class AssociationMembershipConfiguration : IEntityTypeConfiguration<AssociationMembership>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMembership> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_memberships");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.CardNumber).HasMaxLength(40);
        _ = builder.Property(e => e.StatusReason).HasMaxLength(500);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationYear>().WithMany().HasForeignKey(e => e.YearId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationMembershipType>().WithMany().HasForeignKey(e => e.MembershipTypeId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status, e.ValidTo });
        _ = builder.HasIndex(e => new { e.TenantId, e.YearId });
        _ = builder.HasIndex(e => e.MemberId);
    }
}
