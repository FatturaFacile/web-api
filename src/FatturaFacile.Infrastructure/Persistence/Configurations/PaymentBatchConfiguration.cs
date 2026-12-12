// <copyright file="PaymentBatchConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentBatch"/> to the Laravel table "payment_batches". The reference is unique in the tenant.
/// </summary>
public sealed class PaymentBatchConfiguration : IEntityTypeConfiguration<PaymentBatch>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentBatch> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_batches");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.BankAccountId).IsRequired();
        _ = builder.Property(e => e.BatchReference).HasMaxLength(PaymentBatch.ReferenceMaxLength).IsRequired();
        _ = builder.Property(e => e.PaymentMethod).HasMaxLength(PaymentBatch.MethodMaxLength).IsRequired();
        _ = builder.Property(e => e.Format).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PainVersion).HasMaxLength(2).IsRequired();
        _ = builder.Property(e => e.ExecutionDate).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.TotalAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ItemCount);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PreparedBy);
        _ = builder.Property(e => e.Pain001Xml);
        _ = builder.Property(e => e.Pain001MessageId).HasMaxLength(50);
        _ = builder.Property(e => e.XmlSha256).HasMaxLength(64);
        _ = builder.Property(e => e.ExportedAt);
        _ = builder.Property(e => e.ExportedBy);
        _ = builder.Property(e => e.PaymentFlow).HasMaxLength(30);
        _ = builder.Property(e => e.CbiCuc).HasMaxLength(8);
        _ = builder.Property(e => e.CategoryPurpose).HasMaxLength(4);
        _ = builder.Property(e => e.ChargeBearer).HasMaxLength(4);
        _ = builder.Ignore(e => e.HasBeenExported);
        _ = builder.Ignore(e => e.AwaitsOutcome);
        _ = builder.Ignore(e => e.IsSettled);
        _ = builder.Ignore(e => e.IsRiba);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.BankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.BatchReference }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.Pain001MessageId);
    }
}
