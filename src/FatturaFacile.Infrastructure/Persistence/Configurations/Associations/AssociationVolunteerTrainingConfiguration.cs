// <copyright file="AssociationVolunteerTrainingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationVolunteerTraining"/> to the assoc_volunteer_trainings table.
/// </summary>
public sealed class AssociationVolunteerTrainingConfiguration : IEntityTypeConfiguration<AssociationVolunteerTraining>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationVolunteerTraining> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_volunteer_trainings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.HasIndex(e => e.TenantId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
