// <copyright file="FxComplianceFindingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="FxComplianceFinding"/> to the Laravel table "fxh_compliance_findings".</summary>
public sealed class FxComplianceFindingConfiguration : IEntityTypeConfiguration<FxComplianceFinding>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<FxComplianceFinding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("fxh_compliance_findings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SubjectType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.SubjectId);
        _ = builder.Property(e => e.Rule).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.AppliedRate).HasPrecision(10, 4);
        _ = builder.Property(e => e.ReferenceRate).HasPrecision(10, 4);
        _ = builder.Property(e => e.Delta).HasPrecision(10, 4);
        _ = builder.Property(e => e.HiddenDistributionBase).HasPrecision(18, 2);
        _ = builder.Property(e => e.WithholdingTaxAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Blocked);
        _ = builder.Property(e => e.Detail);
        _ = builder.HasIndex(e => new { e.TenantId, e.SubjectType, e.SubjectId });
    }
}
