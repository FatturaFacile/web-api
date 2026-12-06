// <copyright file="SalesCommissionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesCommission"/> to "sales_commissions". The tenant and the representative cascade on delete, the
/// statement, the order and the invoice are cleared when deleted. An invoice accrues at most one commission per
/// sales representative (composite unique index on invoice and representative), so several agents can share an invoice.
/// </summary>
public sealed class SalesCommissionConfiguration : IEntityTypeConfiguration<SalesCommission>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesCommission> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_commissions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(c => c.TenantId);
        _ = builder.Property(c => c.SalesRepresentativeId);
        _ = builder.Property(c => c.SalesOrderId);
        _ = builder.Property(c => c.InvoiceId);
        _ = builder.Property(c => c.BaseAmount).HasPrecision(18, 2);
        _ = builder.Property(c => c.CommissionRate).HasPrecision(18, 2);
        _ = builder.Property(c => c.CommissionAmount).HasPrecision(18, 2);
        _ = builder.Property(c => c.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(c => c.PaidAt);
        _ = builder.Property(c => c.Notes);
        _ = builder.Property(c => c.CommissionStatementId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(c => c.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesRepresentative>().WithMany().HasForeignKey(c => c.SalesRepresentativeId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesCommissionStatement>().WithMany().HasForeignKey(c => c.CommissionStatementId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<SalesOrder>().WithMany().HasForeignKey(c => c.SalesOrderId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(c => c.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(c => c.Status);
        _ = builder.HasIndex(c => new { c.InvoiceId, c.SalesRepresentativeId }).IsUnique();
        _ = builder.HasIndex(c => c.CommissionStatementId);
        _ = builder.HasIndex(c => c.SalesRepresentativeId);
    }
}
