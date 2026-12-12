// <copyright file="IntercompanyFundingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyFunding"/> to the Laravel table "intercompany_funding".
/// </summary>
public sealed class IntercompanyFundingConfiguration : IEntityTypeConfiguration<IntercompanyFunding>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IntercompanyFunding> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("intercompany_funding");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CashPoolId);
        _ = builder.Property(e => e.SourceBankAccountId).IsRequired();
        _ = builder.Property(e => e.DestinationBankAccountId).IsRequired();
        _ = builder.Property(e => e.TransferAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.TransferDate).IsRequired();
        _ = builder.Property(e => e.IntercompanyInterestRate).HasPrecision(6, 4);
        _ = builder.Property(e => e.GlJournalEntryId);
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CashPool>().WithMany().HasForeignKey(e => e.CashPoolId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.SourceBankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasOne<BankAccount>().WithMany().HasForeignKey(e => e.DestinationBankAccountId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => e.CashPoolId);
        _ = builder.HasIndex(e => e.TransferDate);
    }
}
