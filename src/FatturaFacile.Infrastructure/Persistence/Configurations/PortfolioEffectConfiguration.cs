// <copyright file="PortfolioEffectConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortfolioEffect"/> to the Laravel table "portfolio_effects".
/// </summary>
public sealed class PortfolioEffectConfiguration : IEntityTypeConfiguration<PortfolioEffect>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortfolioEffect> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portfolio_effects");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ProtocolNumber).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.EffectType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.EffectNumber).HasMaxLength(PortfolioEffect.NumberMaxLength).IsRequired();
        _ = builder.Property(e => e.IssueDate);
        _ = builder.Property(e => e.DueDate);
        _ = builder.Property(e => e.Amount).HasPrecision(16, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.PaymentPlace).HasMaxLength(120);
        _ = builder.Property(e => e.DomicileBankName).HasMaxLength(120);
        _ = builder.Property(e => e.Abi).HasMaxLength(5);
        _ = builder.Property(e => e.Cab).HasMaxLength(5);
        _ = builder.Property(e => e.Iban).HasMaxLength(34);
        _ = builder.Property(e => e.SwissIid).HasMaxLength(5);
        _ = builder.Property(e => e.Bic).HasMaxLength(11);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.DrawerName).HasMaxLength(140);
        _ = builder.Property(e => e.DraweeName).HasMaxLength(140);
        _ = builder.Property(e => e.PayeeName).HasMaxLength(140);
        _ = builder.Property(e => e.StampRatePerMille).HasPrecision(7, 3);
        _ = builder.Property(e => e.StampDutyExpected).HasPrecision(12, 2);
        _ = builder.Property(e => e.StampDutyDeclared).HasPrecision(12, 2);
        _ = builder.Property(e => e.StampDutyStatus).HasMaxLength(16).IsRequired();
        _ = builder.Property(e => e.ValueDays);
        _ = builder.Property(e => e.RenewedFromEffectId);
        _ = builder.Property(e => e.RenewalInterestAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.CurrentListId);
        _ = builder.Property(e => e.EndorsedToSupplierId);
        _ = builder.Property(e => e.EndorsedAt);
        _ = builder.Property(e => e.BankAccountId);
        _ = builder.Property(e => e.SettledAt);
        _ = builder.Property(e => e.RegistrationJournalEntryId);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ProtocolNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.DueDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId });
        _ = builder.HasIndex(e => new { e.TenantId, e.EffectType, e.EffectNumber });
    }
}
