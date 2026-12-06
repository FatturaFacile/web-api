// <copyright file="PayrollLedgerSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PayrollLedgerSetting"/> to "payroll_ledger_settings": one row per tenant; an account that is removed clears its field.
/// </summary>
public sealed class PayrollLedgerSettingConfiguration : IEntityTypeConfiguration<PayrollLedgerSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayrollLedgerSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("payroll_ledger_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.WageTypeAccountsJson).HasColumnName("wage_type_accounts");
        _ = builder.Ignore(s => s.WageTypeAccounts);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        ConfigureAccount(builder, nameof(PayrollLedgerSetting.SalaryExpenseAccountId));
        ConfigureAccount(builder, nameof(PayrollLedgerSetting.EmployerCostAccountId));
        ConfigureAccount(builder, nameof(PayrollLedgerSetting.ExpenseAllowanceAccountId));
        ConfigureAccount(builder, nameof(PayrollLedgerSetting.EmployeePayableAccountId));
        ConfigureAccount(builder, nameof(PayrollLedgerSetting.SocialPayableAccountId));
        ConfigureAccount(builder, nameof(PayrollLedgerSetting.TaxPayableAccountId));
        ConfigureAccount(builder, nameof(PayrollLedgerSetting.NonCashBenefitAccountId));
        ConfigureAccount(builder, nameof(PayrollLedgerSetting.RoundingAccountId));
        _ = builder.HasIndex(s => s.TenantId).IsUnique().HasFilter("deleted_at IS NULL");
    }

    private static void ConfigureAccount(EntityTypeBuilder<PayrollLedgerSetting> builder, string property)
    {
        _ = builder.Property<Guid?>(property);
        _ = builder.HasOne<LedgerAccount>().WithMany().HasForeignKey(property).OnDelete(DeleteBehavior.SetNull);
    }
}
