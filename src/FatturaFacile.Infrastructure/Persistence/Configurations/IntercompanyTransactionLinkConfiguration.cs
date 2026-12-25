// <copyright file="IntercompanyTransactionLinkConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyTransactionLink"/>.
/// </summary>
public sealed class IntercompanyTransactionLinkConfiguration : IEntityTypeConfiguration<IntercompanyTransactionLink>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyTransactionLink> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_transaction_links");
        _ = builder.Property(e => e.IdempotencyKey).HasMaxLength(80);
        _ = builder.Property(e => e.DocumentType).HasMaxLength(20);
        _ = builder.Property(e => e.SourceDocumentNumber).HasMaxLength(255);
        _ = builder.Property(e => e.MirrorDocumentNumber).HasMaxLength(255);
        _ = builder.Property(e => e.MirrorStatus).HasMaxLength(20);
        _ = builder.Property(e => e.Status).HasMaxLength(20);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.PaymentStatus).HasMaxLength(20);
        _ = builder.Property(e => e.ErrorMessage).HasMaxLength(IntercompanyTransactionLink.ErrorMaxLength);
        _ = builder.Property(e => e.NetAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.TaxAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.GrossAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.SyncedPaidAmount).HasPrecision(20, 4);
        _ = builder.Property(e => e.PaidVariance).HasPrecision(20, 4);
        _ = builder.Property(e => e.Version).IsConcurrencyToken();
        _ = builder.HasIndex(e => new { e.TenantId, e.IdempotencyKey }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasIndex(e => new { e.GroupId, e.DocumentDate });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
