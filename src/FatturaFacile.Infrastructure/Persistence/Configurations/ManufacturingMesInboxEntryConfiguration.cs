// <copyright file="ManufacturingMesInboxEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Manufacturing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManufacturingMesInboxEntry"/>.</summary>
public sealed class ManufacturingMesInboxEntryConfiguration : IEntityTypeConfiguration<ManufacturingMesInboxEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManufacturingMesInboxEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("mfg_mes_inbox");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EventId);
        _ = builder.Property(e => e.EventType).HasMaxLength(60).IsRequired();
        _ = builder.HasIndex(e => new { e.TenantId, e.EventId }).IsUnique();
    }
}
