// <copyright file="PaymentExecutionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PaymentExecution"/> to the Laravel table "payment_executions".
/// </summary>
public sealed class PaymentExecutionConfiguration : IEntityTypeConfiguration<PaymentExecution>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentExecution> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_executions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.PaymentBatchId).IsRequired();
        _ = builder.Property(e => e.Protocol).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.BankTransmissionReference).HasMaxLength(100);
        _ = builder.Property(e => e.Pain002StatusCode).HasMaxLength(20);
        _ = builder.Property(e => e.ClearingTimestamp);
        _ = builder.Property(e => e.ResponsePayloadJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PaymentBatch>().WithMany().HasForeignKey(e => e.PaymentBatchId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.PaymentBatchId);
        _ = builder.HasIndex(e => e.BankTransmissionReference);
    }
}
