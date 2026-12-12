// <copyright file="SddMandateEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Treasury;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="SddMandateEvent"/> to the "sdd_mandate_events" table.</summary>
public sealed class SddMandateEventConfiguration : IEntityTypeConfiguration<SddMandateEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SddMandateEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("sdd_mandate_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.MandateId);
        _ = builder.Property(e => e.Event).HasMaxLength(32).IsRequired();
        _ = builder.Property(e => e.Payload);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.HasIndex(e => e.MandateId);
        _ = builder.HasOne<SddMandate>().WithMany().HasForeignKey(e => e.MandateId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
