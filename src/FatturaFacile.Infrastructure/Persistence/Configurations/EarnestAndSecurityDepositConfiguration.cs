// <copyright file="EarnestAndSecurityDepositConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DownPayments;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EarnestAndSecurityDeposit"/> to the Laravel table "earnest_and_security_deposits".
/// </summary>
public sealed class EarnestAndSecurityDepositConfiguration : IEntityTypeConfiguration<EarnestAndSecurityDeposit>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EarnestAndSecurityDeposit> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("earnest_and_security_deposits");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.ChainId).IsRequired();
        _ = builder.Property(e => e.InstallmentId);
        _ = builder.Property(e => e.DepositType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ReceiptNumber).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IssueDate);
        _ = builder.Property(e => e.PaymentDate);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.VatExemptionCode).HasMaxLength(20);
        _ = builder.Property(e => e.MarcaDaBolloApplied);
        _ = builder.Property(e => e.MarcaDaBolloAmount).HasPrecision(8, 2);
        _ = builder.Property(e => e.PaymentAccount).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.ConvertedInvoiceId);
        _ = builder.Property(e => e.JournalEntryId);
        _ = builder.Property(e => e.ResolutionJournalEntryId);
        _ = builder.Property(e => e.Resolution).HasMaxLength(30);
        _ = builder.Property(e => e.ResolvedAt);
        _ = builder.Property(e => e.PenaltyAmount).HasPrecision(18, 2);
        _ = builder.Property(e => e.Notes);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DownPaymentChain>().WithMany().HasForeignKey(e => e.ChainId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ReceiptNumber }).IsUnique();
        _ = builder.HasIndex(e => e.ChainId);
        _ = builder.HasIndex(e => e.Status);
    }
}
