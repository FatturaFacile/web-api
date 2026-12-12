// <copyright file="RecurringCashItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RecurringCashItem"/> to the Laravel table "treasury_recurring_items".
/// </summary>
public sealed class RecurringCashItemConfiguration : IEntityTypeConfiguration<RecurringCashItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RecurringCashItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("treasury_recurring_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Name).HasMaxLength(RecurringCashItem.NameMaxLength).IsRequired();
        _ = builder.Property(e => e.Category).HasMaxLength(RecurringCashItem.CategoryMaxLength).IsRequired();
        _ = builder.Property(e => e.Direction).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.Frequency).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.NextDate).IsRequired();
        _ = builder.Property(e => e.EndDate);
        _ = builder.Property(e => e.IsActive);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
