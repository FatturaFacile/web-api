// <copyright file="OutboxMessageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="OutboxMessage"/> to the outbox_messages table.</summary>
public sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    /// <summary>The longest stored correlation id.</summary>
    public const int CorrelationIdMaxLength = 128;

    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("outbox_messages");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.EventType).HasMaxLength(DomainEventInvariants.MaxEventTypeLength).IsRequired();
        _ = builder.Property(e => e.Payload).IsRequired();
        _ = builder.Property(e => e.CorrelationId).HasMaxLength(CorrelationIdMaxLength);
        _ = builder.Property(e => e.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.LastError).HasMaxLength(OutboxStateMachine.MaxErrorLength);
        _ = builder.Property(e => e.LockVersion).IsConcurrencyToken();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.Status, e.NextAttemptAt });
        _ = builder.HasIndex(e => new { e.TenantId, e.AggregateId, e.Sequence });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.AggregateId, e.OccurredAt });
    }
}
