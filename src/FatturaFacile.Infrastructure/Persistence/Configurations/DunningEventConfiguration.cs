// <copyright file="DunningEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DunningEvent"/> to the Laravel table "dc_events".</summary>
public sealed class DunningEventConfiguration : IEntityTypeConfiguration<DunningEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DunningEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dc_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerId);
        _ = builder.Property(e => e.Event).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Level);
        _ = builder.Property(e => e.Amount).HasPrecision(15, 2);
        _ = builder.Property(e => e.Currency).HasMaxLength(3);
        _ = builder.Property(e => e.SubjectType).HasMaxLength(30).IsRequired();
        _ = builder.Property(e => e.SubjectId).HasMaxLength(36).IsRequired();
        _ = builder.Property(e => e.Payload);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => new { e.TenantId, e.CustomerId, e.OccurredAt });
    }
}
