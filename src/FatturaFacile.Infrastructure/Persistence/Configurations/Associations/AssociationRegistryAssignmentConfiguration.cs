// <copyright file="AssociationRegistryAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationRegistryAssignment"/> to the assoc_registry_assignments table.
/// </summary>
public sealed class AssociationRegistryAssignmentConfiguration : IEntityTypeConfiguration<AssociationRegistryAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationRegistryAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_registry_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Notes).HasMaxLength(500);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationRegistryType>().WithMany().HasForeignKey(e => e.RegistryTypeId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationYear>().WithMany().HasForeignKey(e => e.YearId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.MemberId, e.ValidFrom });
    }
}
