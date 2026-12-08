// <copyright file="EbillTransmissionEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.SwissEbill;
using FatturaFacile.Infrastructure.Persistence.Conventions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EbillTransmissionEvent"/> to the Laravel table "ebill_transmission_events".
/// </summary>
public sealed class EbillTransmissionEventConfiguration : IEntityTypeConfiguration<EbillTransmissionEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EbillTransmissionEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("ebill_transmission_events");
        _ = builder.HasKey(e => e.Id);
        _ = builder.Property(e => e.Id).ValueGeneratedNever();
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TransmissionId);
        _ = builder.Property(e => e.EventType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.FromStatus).HasMaxLength(30);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(30);
        _ = builder.Property(e => e.Source).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.GatewayEventId).HasMaxLength(EbillWebhookEvent.EventIdMaxLength);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.Details)
            .HasConversion(JsonColumnConversions.JsonMapConverter, JsonColumnConversions.JsonMapComparer);
        _ = builder.Property(e => e.CreatedBy);
        _ = builder.Property(e => e.CreatedAt);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<EbillTransmission>().WithMany().HasForeignKey(e => e.TransmissionId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TransmissionId, e.OccurredAt });
        _ = builder.HasIndex(e => e.TenantId);
    }
}
