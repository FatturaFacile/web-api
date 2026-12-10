// <copyright file="CpqAuditEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Quoting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="CpqAuditEvent"/> to "cpq_audit_events". The position of an event is unique in its quote revision.
/// </summary>
public sealed class CpqAuditEventConfiguration : IEntityTypeConfiguration<CpqAuditEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<CpqAuditEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("cpq_audit_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.QuoteId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.EventName).HasColumnName("event").HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Actor).HasMaxLength(190);
        _ = builder.Property(e => e.IpAddress).HasMaxLength(45);
        _ = builder.Property(e => e.Payload);
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(64);
        _ = builder.Property(e => e.EventHash).HasMaxLength(64).IsRequired();
        _ = builder.Property(e => e.OccurredAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<CpqQuote>().WithMany().HasForeignKey(e => e.QuoteId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.QuoteId, e.Sequence }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.EventName });
    }
}
