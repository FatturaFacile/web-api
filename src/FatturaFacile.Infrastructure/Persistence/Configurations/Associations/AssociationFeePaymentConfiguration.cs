// <copyright file="AssociationFeePaymentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationFeePayment"/> to the assoc_fee_payments table.
/// </summary>
public sealed class AssociationFeePaymentConfiguration : IEntityTypeConfiguration<AssociationFeePayment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationFeePayment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_fee_payments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Amount).HasPrecision(12, 2);
        _ = builder.Property(e => e.Method).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Reference).HasMaxLength(100);
        _ = builder.Property(e => e.ReversalReason).HasMaxLength(255);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssociationFeeInstalment>().WithMany().HasForeignKey(e => e.FeeInstalmentId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationMember>().WithMany().HasForeignKey(e => e.MemberId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<AssociationReceipt>().WithMany().HasForeignKey(e => e.ReceiptId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.FeeInstalmentId);
    }
}
