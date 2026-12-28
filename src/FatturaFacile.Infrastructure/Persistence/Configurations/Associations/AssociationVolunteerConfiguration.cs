// <copyright file="AssociationVolunteerConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>EF Core mapping of <see cref="AssociationVolunteer"/>.</summary>
public sealed class AssociationVolunteerConfiguration : IEntityTypeConfiguration<AssociationVolunteer>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationVolunteer> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_volunteers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Activity).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(100);
        _ = builder.Property(e => e.Insurer).HasMaxLength(255);
        _ = builder.Property(e => e.InsurancePolicy).HasMaxLength(100);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.StartedOn });
        _ = builder.HasIndex(e => new { e.TenantId, e.MemberId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
