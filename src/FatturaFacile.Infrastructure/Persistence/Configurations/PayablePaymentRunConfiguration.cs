// <copyright file="PayablePaymentRunConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PayablePaymentRun"/> to "ap_payment_runs". The suppliers and the excluded items are JSON text columns.
/// </summary>
public sealed class PayablePaymentRunConfiguration : IEntityTypeConfiguration<PayablePaymentRun>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayablePaymentRun> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ap_payment_runs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RunNumber).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.CutoffDate);
        _ = builder.Property(e => e.ExecutionDate);
        _ = builder.Property(e => e.BankAccountId);
        _ = builder.Property(e => e.IncludeSkonto);
        _ = builder.Property(e => e.NetCreditNotes);
        _ = builder.Property(e => e.SupplierIds);
        _ = builder.Property(e => e.DebitTotal).HasPrecision(18, 2);
        _ = builder.Property(e => e.CreditNettedTotal).HasPrecision(18, 2);
        _ = builder.Property(e => e.SkontoTotal).HasPrecision(18, 2);
        _ = builder.Property(e => e.NetTotal).HasPrecision(18, 2);
        _ = builder.Property(e => e.ItemsCount);
        _ = builder.Property(e => e.TransfersCount);
        _ = builder.Property(e => e.Excluded);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.SubmittedBy);
        _ = builder.Property(e => e.SubmittedAt);
        _ = builder.Property(e => e.ApprovedBy);
        _ = builder.Property(e => e.ApprovedAt);
        _ = builder.Property(e => e.RejectedBy);
        _ = builder.Property(e => e.RejectedAt);
        _ = builder.Property(e => e.RejectionReason);
        _ = builder.Property(e => e.ExecutedBy);
        _ = builder.Property(e => e.ExecutedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
