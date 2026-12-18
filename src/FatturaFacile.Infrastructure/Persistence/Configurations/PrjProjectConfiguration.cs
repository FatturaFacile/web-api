// <copyright file="PrjProjectConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjProject"/>.</summary>
public sealed class PrjProjectConfiguration : IEntityTypeConfiguration<PrjProject>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjProject> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_projects");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ProjectNumber).HasMaxLength(100).IsRequired();
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Description).HasMaxLength(5000);
        _ = builder.Property(e => e.ContactId);
        _ = builder.Property(e => e.ParentProjectId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.ProjectManagerUserId);
        _ = builder.Property(e => e.ProjectType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BillingMethod).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.RevenueRecognitionMethod).HasMaxLength(40);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ContractValue).HasPrecision(18, 2);
        _ = builder.Property(e => e.ProgressPercentage).HasPrecision(5, 2);
        _ = builder.Property(e => e.HealthStatus).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.CupCode).HasMaxLength(15);
        _ = builder.Property(e => e.CigCode).HasMaxLength(10);
        _ = builder.Property(e => e.SdiReferenceBlock).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SectorType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.WorkingDaysMask).HasMaxLength(7).IsRequired();
        _ = builder.Property(e => e.NonWorkingDates);
        _ = builder.Property(e => e.AutoSchedule);
        _ = builder.Property(e => e.TargetMarginPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.PlannedStartDate);
        _ = builder.Property(e => e.PlannedEndDate);
        _ = builder.Property(e => e.ActualStartDate);
        _ = builder.Property(e => e.ActualEndDate);
        _ = builder.Property(e => e.BaselineStartDate);
        _ = builder.Property(e => e.BaselineEndDate);
        _ = builder.Property(e => e.BaselinedAt);
        _ = builder.Property(e => e.ClosedAt);
        _ = builder.Property(e => e.ClosedBy);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyId, e.ProjectNumber }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
    }
}
