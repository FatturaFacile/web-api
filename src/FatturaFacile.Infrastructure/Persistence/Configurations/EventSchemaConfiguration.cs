// <copyright file="EventSchemaConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Outbox;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="EventSchema"/> to the event_schemas table.</summary>
public sealed class EventSchemaConfiguration : IEntityTypeConfiguration<EventSchema>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EventSchema> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("event_schemas");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.EventType).HasMaxLength(DomainEventInvariants.MaxEventTypeLength).IsRequired();
        _ = builder.Property(e => e.SchemaJson).IsRequired();
        _ = builder.HasIndex(e => new { e.EventType, e.Version }).IsUnique();
    }
}
