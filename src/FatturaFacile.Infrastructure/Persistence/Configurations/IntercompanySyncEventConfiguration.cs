// <copyright file="IntercompanySyncEventConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="IntercompanySyncEvent"/>.
/// </summary>
public sealed class IntercompanySyncEventConfiguration : IEntityTypeConfiguration<IntercompanySyncEvent>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IntercompanySyncEvent> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.ToTable("ic_sync_events");
        _ = builder.Property(e => e.Event).HasMaxLength(40);
        _ = builder.Property(e => e.MessageKey).HasMaxLength(120);
        _ = builder.Property(e => e.Amount).HasPrecision(20, 4);
        _ = builder.HasIndex(e => e.TransactionId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
