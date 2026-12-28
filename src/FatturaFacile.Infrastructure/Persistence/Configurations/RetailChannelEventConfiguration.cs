// <copyright file="RetailChannelEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>The mapping of <see cref="RetailChannelEvent"/>.</summary>
public sealed class RetailChannelEventConfiguration : IEntityTypeConfiguration<RetailChannelEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RetailChannelEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("retail_channel_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.Type).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Channel).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.PayloadJson).IsRequired();
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.Sequence }).IsUnique();
    }
}
