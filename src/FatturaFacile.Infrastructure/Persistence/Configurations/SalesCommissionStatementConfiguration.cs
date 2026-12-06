// <copyright file="SalesCommissionStatementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesCommissionStatement"/> to "sales_commission_statements". The representative is restricted on delete
/// (the statement is an accounting record), the tenant cascades.
/// </summary>
public sealed class SalesCommissionStatementConfiguration : IEntityTypeConfiguration<SalesCommissionStatement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesCommissionStatement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_commission_statements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.SalesRepresentativeId);
        _ = builder.Property(s => s.PeriodStart);
        _ = builder.Property(s => s.PeriodEnd);
        _ = builder.Property(s => s.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(s => s.TotalBase).HasPrecision(18, 2);
        _ = builder.Property(s => s.TotalCommission).HasPrecision(18, 2);
        _ = builder.Property(s => s.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.ApprovedBy);
        _ = builder.Property(s => s.ApprovedAt);
        _ = builder.Property(s => s.PaidAt);
        _ = builder.Property(s => s.LedgerStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(s => s.JournalEntryId);
        _ = builder.Property(s => s.LedgerError);
        _ = builder.Ignore(s => s.IsPendingPosting);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesRepresentative>().WithMany().HasForeignKey(s => s.SalesRepresentativeId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(s => new { s.TenantId, s.PeriodStart });
        _ = builder.HasIndex(s => s.SalesRepresentativeId);
    }
}
