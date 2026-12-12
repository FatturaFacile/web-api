// <copyright file="RmaStatusHistoryEntryConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.RmaEngine;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="RmaStatusHistoryEntry"/> to the table "rma_engine_status_history".
/// </summary>
public sealed class RmaStatusHistoryEntryConfiguration : IEntityTypeConfiguration<RmaStatusHistoryEntry>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RmaStatusHistoryEntry> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("rma_engine_status_history");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);

        _ = builder.Property(h => h.TenantId);
        _ = builder.Property(h => h.RmaId);
        _ = builder.Property(h => h.FromStatus).HasMaxLength(20);
        _ = builder.Property(h => h.ToStatus).HasMaxLength(20).IsRequired();
        _ = builder.Property(h => h.ActorId);
        _ = builder.Property(h => h.Note).HasMaxLength(RmaStatusHistoryEntry.NoteMaxLength);
        _ = builder.Property(h => h.Metadata);

        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(h => h.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<RmaAuthorization>().WithMany().HasForeignKey(h => h.RmaId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(h => new { h.TenantId, h.RmaId });
    }
}
