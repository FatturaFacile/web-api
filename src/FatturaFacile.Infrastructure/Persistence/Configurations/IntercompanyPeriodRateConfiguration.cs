// <copyright file="IntercompanyPeriodRateConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanyPeriodRate"/>.
/// </summary>
public sealed class IntercompanyPeriodRateConfiguration : IEntityTypeConfiguration<IntercompanyPeriodRate>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanyPeriodRate> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_period_rates");
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.GroupCurrency).HasMaxLength(3);
        _ = builder.Property(e => e.RateType).HasMaxLength(20);
        _ = builder.Property(e => e.Rate).HasPrecision(20, 8);
        _ = builder.Property(e => e.Note).HasMaxLength(500);
        _ = builder.HasIndex(e => new { e.TenantId, e.GroupCurrency, e.Currency, e.RateType, e.PeriodEnd }).IsUnique().HasFilter("deleted_at IS NULL");
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
