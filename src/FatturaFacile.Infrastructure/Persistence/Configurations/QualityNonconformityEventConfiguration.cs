// <copyright file="QualityNonconformityEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Quality;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="QualityNonconformityEvent"/>.</summary>
public sealed class QualityNonconformityEventConfiguration : IEntityTypeConfiguration<QualityNonconformityEvent>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<QualityNonconformityEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("qms_nonconformity_events");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.NonconformityId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.Event).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.FromStatus).HasMaxLength(30);
        _ = builder.Property(e => e.ToStatus).HasMaxLength(30);
        _ = builder.Property(e => e.ActorId);
        _ = builder.Property(e => e.Payload);
        _ = builder.HasIndex(e => new { e.NonconformityId, e.Sequence }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.NonconformityId });
    }
}
