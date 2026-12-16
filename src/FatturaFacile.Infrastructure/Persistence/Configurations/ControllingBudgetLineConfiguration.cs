// <copyright file="ControllingBudgetLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Controlling;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ControllingBudgetLine"/> to the Laravel table "controlling_budget_lines".</summary>
public sealed class ControllingBudgetLineConfiguration : IEntityTypeConfiguration<ControllingBudgetLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ControllingBudgetLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("controlling_budget_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PlanId);
        _ = builder.Property(e => e.AccountCode).HasMaxLength(40);
        _ = builder.Property(e => e.NatureType).HasMaxLength(24).IsRequired();
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.JobId);
        _ = builder.Property(e => e.ProductFamilyId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.CountryCode).HasMaxLength(2);
        _ = builder.Property(e => e.RegionCode).HasMaxLength(16);
        _ = builder.Property(e => e.SalesAgentId);
        _ = builder.Property(e => e.ProductionDepartmentId);
        _ = builder.Property(e => e.Month01).HasColumnName("month_01").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month02).HasColumnName("month_02").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month03).HasColumnName("month_03").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month04).HasColumnName("month_04").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month05).HasColumnName("month_05").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month06).HasColumnName("month_06").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month07).HasColumnName("month_07").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month08).HasColumnName("month_08").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month09).HasColumnName("month_09").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month10).HasColumnName("month_10").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month11).HasColumnName("month_11").HasPrecision(18, 4);
        _ = builder.Property(e => e.Month12).HasColumnName("month_12").HasPrecision(18, 4);
        _ = builder.Property(e => e.AnnualTotal).HasPrecision(18, 4);
        _ = builder.Property(e => e.TargetQuantity).HasPrecision(18, 4);
        _ = builder.Property(e => e.TargetAmount).HasPrecision(18, 4);
        _ = builder.Property(e => e.TargetMarginPercent).HasPrecision(8, 4);
        _ = builder.Property(e => e.DistributionDriver).HasMaxLength(24).IsRequired();
        _ = builder.HasOne<ControllingBudgetPlan>().WithMany().HasForeignKey(e => e.PlanId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.PlanId });
    }
}
