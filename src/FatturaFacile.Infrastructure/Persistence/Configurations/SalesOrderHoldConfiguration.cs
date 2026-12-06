// <copyright file="SalesOrderHoldConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SalesOrderHold"/> to "sales_order_holds". The tenant cascades on delete, as in Laravel.
/// </summary>
public sealed class SalesOrderHoldConfiguration : IEntityTypeConfiguration<SalesOrderHold>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SalesOrderHold> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sales_order_holds");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SalesOrderId).IsRequired();
        _ = builder.Property(e => e.HoldType).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.HoldReason).IsRequired();
        _ = builder.Property(e => e.PlacedBy);
        _ = builder.Property(e => e.PlacedAt);
        _ = builder.Property(e => e.ReleasedBy);
        _ = builder.Property(e => e.ReleasedAt);
        _ = builder.Property(e => e.ReleaseNotes);
        _ = builder.Ignore(e => e.IsActive);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SalesOrder>().WithMany().HasForeignKey(e => e.SalesOrderId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.Status);
        _ = builder.HasIndex(e => e.SalesOrderId);
    }
}
