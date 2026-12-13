// <copyright file="BankCreditLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollectionRemittances;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="BankCreditLine"/> to the Laravel table "bank_credit_lines".</summary>
public sealed class BankCreditLineConfiguration : IEntityTypeConfiguration<BankCreditLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<BankCreditLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("bank_credit_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyBankAccountId);
        _ = builder.Property(e => e.FacilityType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.GrantedLimitAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.UtilizedAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.AvailableAmount).HasPrecision(16, 2);
        _ = builder.Property(e => e.InterestRatePercentage).HasPrecision(7, 4);
        _ = builder.Property(e => e.CommissionFeeAmount).HasPrecision(14, 2);
        _ = builder.Property(e => e.AdvancePercentage).HasPrecision(6, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.ValidFrom);
        _ = builder.Property(e => e.ValidTo);
        _ = builder.Property(e => e.IsActive);
        _ = builder.Ignore(e => e.UtilizationPercentage);
        _ = builder.HasIndex(e => new { e.TenantId, e.CompanyBankAccountId, e.FacilityType });
    }
}
