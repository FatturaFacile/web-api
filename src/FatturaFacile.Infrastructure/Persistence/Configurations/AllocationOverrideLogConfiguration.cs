// <copyright file="AllocationOverrideLogConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="AllocationOverrideLog"/> to "allocation_override_logs".
/// </summary>
public sealed class AllocationOverrideLogConfiguration : IEntityTypeConfiguration<AllocationOverrideLog>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AllocationOverrideLog> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("allocation_override_logs");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(l => l.TenantId);
        _ = builder.Property(l => l.SalesOrderId);
        _ = builder.Property(l => l.SalesOrderLineId);
        _ = builder.Property(l => l.PickListId);
        _ = builder.Property(l => l.PickLineId);
        _ = builder.Property(l => l.StockItemId);
        _ = builder.Property(l => l.ProductId);
        _ = builder.Property(l => l.SelectedLotId);
        _ = builder.Property(l => l.RecommendedFefoLotId);
        _ = builder.Property(l => l.ViolationType).HasMaxLength(30).IsRequired();
        _ = builder.Property(l => l.EnforcementMode).HasMaxLength(30).IsRequired();
        _ = builder.Property(l => l.OverrideReasonCode).HasMaxLength(50).IsRequired();
        _ = builder.Property(l => l.JustificationNotes).IsRequired();
        _ = builder.Property(l => l.CalculatedResidualDays);
        _ = builder.Property(l => l.CalculatedResidualPercent).HasPrecision(8, 2);
        _ = builder.Property(l => l.RequiredResidualDays);
        _ = builder.Property(l => l.RequiredResidualPercent).HasPrecision(8, 2);
        _ = builder.Property(l => l.RequestedByUserId);
        _ = builder.Property(l => l.AuthorizedByUserId);
        _ = builder.Property(l => l.AuthorizedAt);
        _ = builder.Property(l => l.IpAddress).HasMaxLength(45);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(l => l.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<StockItem>().WithMany().HasForeignKey(l => l.StockItemId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(l => l.SelectedLotId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<StockLot>().WithMany().HasForeignKey(l => l.RecommendedFefoLotId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<StockPickList>().WithMany().HasForeignKey(l => l.PickListId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(l => new { l.TenantId, l.AuthorizedAt });
        _ = builder.HasIndex(l => l.StockItemId);
    }
}
