// <copyright file="SupplierQualificationScoreConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierQualificationScore"/> to "sp_qualification_scores".</summary>
public sealed class SupplierQualificationScoreConfiguration : IEntityTypeConfiguration<SupplierQualificationScore>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierQualificationScore> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_qualification_scores");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.AssessmentId);
        _ = builder.Property(e => e.CriterionId);
        _ = builder.Property(e => e.Score).HasPrecision(6, 2);
        _ = builder.Property(e => e.Notes).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssessmentId, e.CriterionId }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<SupplierQualificationAssessment>().WithMany().HasForeignKey(e => e.AssessmentId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SupplierQualificationCriterion>().WithMany().HasForeignKey(e => e.CriterionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
