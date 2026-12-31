// <copyright file="AssociationProcessingActivityConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationProcessingActivity"/>.</summary>
public sealed class AssociationProcessingActivityConfiguration : IEntityTypeConfiguration<AssociationProcessingActivity>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationProcessingActivity> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_processing_activities");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        // A draft that is finalized meanwhile must not be overwritten by a late edit.
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.DataSubjects).HasJsonListConversion().IsRequired();
        _ = builder.Property(e => e.DataCategories).HasJsonListConversion().IsRequired();
        _ = builder.Property(e => e.Purposes).HasJsonListConversion().IsRequired();
        _ = builder.Property(e => e.LegalBases).HasJsonListConversion().IsRequired();
        _ = builder.Property(e => e.CollectionMethods).HasJsonListConversion();
        _ = builder.Property(e => e.Recipients).HasJsonListConversion();
        _ = builder.Property(e => e.Storage).HasMaxLength(2000);
        _ = builder.Property(e => e.Retention).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.TransfersOutsideEu).HasMaxLength(500);
        _ = builder.Property(e => e.SecurityMeasures).HasMaxLength(5000);
        _ = builder.Property(e => e.EndOfProcessing).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.FamilyId, e.Version }).IsUnique();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
