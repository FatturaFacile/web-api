// <copyright file="PrjExpenseReportConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="PrjExpenseReport"/>.</summary>
public sealed class PrjExpenseReportConfiguration : IEntityTypeConfiguration<PrjExpenseReport>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PrjExpenseReport> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("prj_expense_reports");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.EmployeeUserId);
        _ = builder.Property(e => e.Title).HasMaxLength(200).IsRequired();
        _ = builder.Property(e => e.PeriodStart);
        _ = builder.Property(e => e.PeriodEnd);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TotalAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.BillableAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ReimbursableAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.RejectedBy);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(1000);
        _ = builder.Property(e => e.PaidAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.EmployeeUserId, e.Status });
    }
}
