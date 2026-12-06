// <copyright file="SalesCommissionSettingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesCommissionSetting"/> to "sales_commission_settings". The tenant cascades on delete; the two account
/// columns carry no foreign key yet because the chart of accounts is ported with the accounting slice.
/// </summary>
public sealed class SalesCommissionSettingConfiguration : IEntityTypeConfiguration<SalesCommissionSetting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesCommissionSetting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_commission_settings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(s => s.TenantId);
        _ = builder.Property(s => s.ExpenseAccountId);
        _ = builder.Property(s => s.PayableAccountId);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(s => s.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
