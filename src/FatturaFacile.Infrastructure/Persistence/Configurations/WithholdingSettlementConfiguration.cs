// <copyright file="WithholdingSettlementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="WithholdingSettlement"/> to the Laravel table "withholding_settlements": one settlement per tenant and month; the
/// payment entry is a foreign key that is cleared when the entry is deleted.
/// </summary>
public sealed class WithholdingSettlementConfiguration : IEntityTypeConfiguration<WithholdingSettlement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<WithholdingSettlement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("withholding_settlements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.Year);
        _ = builder.Property(s => s.Month);
        _ = builder.Property(s => s.Currency).HasMaxLength(WithholdingSettlement.CurrencyLength).IsRequired();
        _ = builder.Property(s => s.TotalWithheld).HasPrecision(18, 2);
        _ = builder.Property(s => s.TotalF24).HasPrecision(18, 2);
        _ = builder.Property(s => s.DueDate);
        _ = builder.Property(s => s.Status).HasMaxLength(WithholdingSettlement.StatusMaxLength).IsRequired();
        _ = builder.Property(s => s.PaymentDate);
        _ = builder.Property(s => s.PaymentJournalId);
        _ = builder.Property(s => s.CalculatedBy);
        _ = builder.Property(s => s.PaidBy);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<JournalEntry>().WithMany().HasForeignKey(s => s.PaymentJournalId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(s => new { s.TenantId, s.Year, s.Month }).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
