// <copyright file="AssociationSportCollaboratorConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationSportCollaborator"/> to the assoc_sport_collaborators table.
/// </summary>
public sealed class AssociationSportCollaboratorConfiguration : IEntityTypeConfiguration<AssociationSportCollaborator>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationSportCollaborator> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_sport_collaborators");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Role).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Qualification).HasMaxLength(255);
        _ = builder.Property(e => e.Insurer).HasMaxLength(255);
        _ = builder.Property(e => e.InsurancePolicy).HasMaxLength(100);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
