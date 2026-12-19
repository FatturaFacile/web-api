// <copyright file="ExpenseReportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ExpenseReport"/> to the exm_reports table.</summary>
public sealed class ExpenseReportConfiguration : IEntityTypeConfiguration<ExpenseReport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ExpenseReport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("exm_reports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ReportNumber).HasMaxLength(30);
        _ = builder.Property(e => e.Title).HasMaxLength(200);
        _ = builder.Property(e => e.EmployeeId);
        _ = builder.Property(e => e.UserId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.Jurisdiction).HasMaxLength(2);
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ApprovedAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReimbursableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.NonReimbursableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TaxableAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.RejectionReason);
        _ = builder.Property(e => e.PostedAt);
        _ = builder.Property(e => e.ReimbursedAt);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ReportNumber });
        _ = builder.HasIndex(e => e.UserId);
    }
}
