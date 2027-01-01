// <copyright file="SupplierQualificationCriterionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierQualificationCriterion"/> to "sp_qualification_criteria".</summary>
public sealed class SupplierQualificationCriterionConfiguration : IEntityTypeConfiguration<SupplierQualificationCriterion>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierQualificationCriterion> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_qualification_criteria");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Code).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(150).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(2000);
        _ = builder.Property(e => e.Weight).HasPrecision(7, 2);
        _ = builder.Property(e => e.MaxScore);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Property(e => e.SortOrder);
        _ = builder.HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
