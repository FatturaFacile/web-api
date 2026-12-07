// <copyright file="IntragroupDividendConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntragroupDividend"/> to the Laravel table "gl_intragroup_dividends": the dividends go with their group.
/// </summary>
public sealed class IntragroupDividendConfiguration : IEntityTypeConfiguration<IntragroupDividend>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<IntragroupDividend> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("gl_intragroup_dividends");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(d => d.TenantId);
        _ = builder.Property(d => d.GroupId).IsRequired();
        _ = builder.Property(d => d.PayerTenantId).IsRequired();
        _ = builder.Property(d => d.ReceiverTenantId).IsRequired();
        _ = builder.Property(d => d.DividendDate);
        _ = builder.Property(d => d.Amount).HasPrecision(18, IntragroupDividend.AmountDecimals);
        _ = builder.Property(d => d.IncomeAccountId).IsRequired();
        _ = builder.Property(d => d.EquityAccountId).IsRequired();

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(d => d.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ConsolidationGroup>().WithMany().HasForeignKey(d => d.GroupId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(d => d.TenantId);
        _ = builder.HasIndex(d => new { d.GroupId, d.DividendDate });
    }
}
