// <copyright file="PayableOpenItemEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PayableOpenItemEvent"/> to "ap_open_item_events"; the history goes with its open item on delete.
/// </summary>
public sealed class PayableOpenItemEventConfiguration : IEntityTypeConfiguration<PayableOpenItemEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PayableOpenItemEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ap_open_item_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.OpenItemId).IsRequired();
        _ = builder.Property(e => e.EventName).HasColumnName("event").HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.FromStatus).HasMaxLength(30);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(30);
        _ = builder.Property(e => e.Reason);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.Context);
        _ = builder.Property(e => e.OccurredAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PayableOpenItem>().WithMany().HasForeignKey(e => e.OpenItemId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.OpenItemId);
    }
}
