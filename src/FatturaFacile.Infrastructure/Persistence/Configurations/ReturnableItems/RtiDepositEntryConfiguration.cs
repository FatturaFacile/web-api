// <copyright file="RtiDepositEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.ReturnableItems;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.ReturnableItems;

/// <summary>
/// Mapping of <see cref="RtiDepositEntry"/>.
/// </summary>
public sealed class RtiDepositEntryConfiguration : IEntityTypeConfiguration<RtiDepositEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RtiDepositEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rti_deposit_entries");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntryNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.EntryType).HasMaxLength(12).IsRequired();
        _ = builder.Property(e => e.CounterpartyType).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.VatNature).HasMaxLength(8);
        _ = builder.Property(e => e.Quantity).HasPrecision(14, 3);
        _ = builder.Property(e => e.UnitAmount).HasPrecision(14, 4);
        _ = builder.Property(e => e.Amount).HasPrecision(14, 2);
        _ = builder.Property(e => e.VatRate).HasPrecision(6, 2);
        _ = builder.Property(e => e.VatAmount).HasPrecision(14, 2);
        _ = builder.HasIndex(e => new { e.TenantId, e.CounterpartyId });
        _ = builder.HasIndex(e => new { e.TenantId, e.MovementId });
        _ = builder.HasIndex(e => new { e.TenantId, e.SettlesEntryId });
        _ = builder.HasIndex(e => new { e.TenantId, e.BillingId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
