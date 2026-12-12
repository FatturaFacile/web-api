// <copyright file="AdvanceReplacementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Returns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AdvanceReplacement"/> to the table "returns_advance_replacements".
/// </summary>
public sealed class AdvanceReplacementConfiguration : IEntityTypeConfiguration<AdvanceReplacement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AdvanceReplacement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("returns_advance_replacements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(r => r.TenantId);
        _ = builder.Property(r => r.ReplacementNumber).HasMaxLength(AdvanceReplacement.NumberMaxLength).IsRequired();
        _ = builder.Property(r => r.CustomerReturnId);
        _ = builder.Property(r => r.RmaId);
        _ = builder.Property(r => r.ContactId);
        _ = builder.Property(r => r.OriginalInvoiceId);
        _ = builder.Property(r => r.FaultyProductId);
        _ = builder.Property(r => r.FaultySerialNumber).HasMaxLength(AdvanceReplacement.SerialMaxLength);
        _ = builder.Property(r => r.ReplacementProductId);
        _ = builder.Property(r => r.ReplacementSerialNumber).HasMaxLength(AdvanceReplacement.SerialMaxLength);
        _ = builder.Property(r => r.ReplacementUnitType).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.RefurbishedItemId);
        _ = builder.Property(r => r.Quantity).HasPrecision(18, 4);
        _ = builder.Property(r => r.WarehouseId);
        _ = builder.Property(r => r.OutboundStockMovementId);
        _ = builder.Property(r => r.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(r => r.ShippedOn);
        _ = builder.Property(r => r.SlaDays);
        _ = builder.Property(r => r.ReturnDueOn);
        _ = builder.Property(r => r.DefectiveReceivedAt);
        _ = builder.Property(r => r.PenaltyAmount).HasPrecision(18, 2);
        _ = builder.Property(r => r.Currency).HasMaxLength(AdvanceReplacement.CurrencyLength).IsRequired();
        _ = builder.Property(r => r.PenaltyInvoiceId);
        _ = builder.Property(r => r.PenaltyInvoiceNumber).HasMaxLength(AdvanceReplacement.InvoiceNumberMaxLength);
        _ = builder.Property(r => r.BilledAt);
        _ = builder.Property(r => r.Notes).HasMaxLength(AdvanceReplacement.NotesMaxLength);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(r => r.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(r => new { r.TenantId, r.ReplacementNumber }).IsUnique();
        _ = builder.HasIndex(r => new { r.TenantId, r.Status });
        _ = builder.HasIndex(r => new { r.TenantId, r.ReturnDueOn });
        _ = builder.HasIndex(r => new { r.TenantId, r.ContactId });
    }
}
