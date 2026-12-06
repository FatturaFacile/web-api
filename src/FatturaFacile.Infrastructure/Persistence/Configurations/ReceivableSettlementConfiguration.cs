// <copyright file="ReceivableSettlementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="ReceivableSettlement"/> to "receivable_allocations". The tenant cascades on delete, as in Laravel.
/// </summary>
public sealed class ReceivableSettlementConfiguration : IEntityTypeConfiguration<ReceivableSettlement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ReceivableSettlement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("receivable_allocations");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ReceivableItemId).IsRequired();
        _ = builder.Property(e => e.SourceType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.Origin).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SourceId);
        _ = builder.Property(e => e.SourceReference).HasMaxLength(ReceivableSettlement.ReferenceMaxLength);
        _ = builder.Property(e => e.Amount).HasPrecision(18, 2);
        _ = builder.Property(e => e.ValueDate);
        _ = builder.Property(e => e.Notes);
        _ = builder.Property(e => e.AllocatedBy);
        _ = builder.Property(e => e.ReversedAt);
        _ = builder.Property(e => e.ReversedBy);
        _ = builder.Ignore(e => e.IsReversed);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<ReceivableOpenItem>().WithMany().HasForeignKey(e => e.ReceivableItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.ReceivableItemId);
        _ = builder.HasIndex(e => new { e.SourceType, e.SourceId });
    }
}
