// <copyright file="CompanyAccountingSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="CompanyAccountingSetting"/> to "company_accounting_settings", one live row per company.</summary>
public sealed class CompanyAccountingSettingConfiguration : IEntityTypeConfiguration<CompanyAccountingSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CompanyAccountingSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("company_accounting_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.CompanyId).IsRequired();
        _ = builder.Property(s => s.IcReceivableAccountId);
        _ = builder.Property(s => s.IcPayableAccountId);
        _ = builder.Property(s => s.IcRevenueAccountId);
        _ = builder.Property(s => s.IcExpenseAccountId);
        _ = builder.Property(s => s.VatPayableAccountId);
        _ = builder.Property(s => s.VatReceivableAccountId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Company>().WithMany().HasForeignKey(s => s.CompanyId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(s => s.CompanyId).IsUnique().HasFilter("deleted_at IS NULL");
    }
}
