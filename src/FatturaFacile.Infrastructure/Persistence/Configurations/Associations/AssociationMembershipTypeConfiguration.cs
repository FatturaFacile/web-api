// <copyright file="AssociationMembershipTypeConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationMembershipType"/> to the assoc_membership_types table.
/// </summary>
public sealed class AssociationMembershipTypeConfiguration : IEntityTypeConfiguration<AssociationMembershipType>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMembershipType> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_membership_types");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Code).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationFeePlan>().WithMany().HasForeignKey(e => e.FeePlanId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.IsActive });
    }
}
