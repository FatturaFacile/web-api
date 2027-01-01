// <copyright file="SupplierQualificationAssessmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SupplierPortals;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.SupplierPortals;

/// <summary>Maps <see cref="SupplierQualificationAssessment"/> to "sp_qualification_assessments".</summary>
public sealed class SupplierQualificationAssessmentConfiguration : IEntityTypeConfiguration<SupplierQualificationAssessment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SupplierQualificationAssessment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sp_qualification_assessments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.OnboardingId);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.TotalScore).HasPrecision(6, 2);
        _ = builder.Property(e => e.Band).HasMaxLength(1);
        _ = builder.Property(e => e.Outcome).HasMaxLength(20);
        _ = builder.Property(e => e.AssessedBy);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.Property(e => e.Notes).HasMaxLength(2000);
        _ = builder.HasIndex(e => new { e.TenantId, e.SupplierId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
