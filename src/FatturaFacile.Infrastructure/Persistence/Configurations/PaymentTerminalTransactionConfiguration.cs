// <copyright file="PaymentTerminalTransactionConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalPrinters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="PaymentTerminalTransaction"/>.</summary>
public sealed class PaymentTerminalTransactionConfiguration : IEntityTypeConfiguration<PaymentTerminalTransaction>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PaymentTerminalTransaction> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payment_terminal_transactions");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.PosOrderId);
        _ = builder.Property(e => e.FiscalDeviceId);
        _ = builder.Property(e => e.Provider).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();

        // A callback and a status check that finish together must not overwrite each other: the second write conflicts.
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired().IsConcurrencyToken();
        _ = builder.Property(e => e.TerminalReferenceId).HasMaxLength(100);
        _ = builder.Property(e => e.AuthorizationCode).HasMaxLength(40);
        _ = builder.Property(e => e.MaskedPan).HasMaxLength(25);
        _ = builder.Property(e => e.CardBrand).HasMaxLength(30);
        _ = builder.Property(e => e.QrPayload);
        _ = builder.Property(e => e.RawRequest);
        _ = builder.Property(e => e.RawResponse);
        _ = builder.Property(e => e.CompletedAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.FiscalDeviceId, e.Status });
        _ = builder.HasIndex(e => new { e.Provider, e.TerminalReferenceId }).IsUnique().HasFilter("terminal_reference_id IS NOT NULL AND deleted_at IS NULL");
    }
}
