// <copyright file="EntryMovementConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="EntryMovement"/> to the Laravel table "agc_entry_movements".
/// </summary>
public sealed class EntryMovementConfiguration : IEntityTypeConfiguration<EntryMovement>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<EntryMovement> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("agc_entry_movements");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.EntryId);
        _ = builder.Property(e => e.Kind).HasMaxLength(MovementKinds.MaxLength).IsRequired();
        _ = builder.Property(e => e.Amount).HasPrecision(14, 2);
        _ = builder.Property(e => e.OccurredOn);
        _ = builder.Property(e => e.Note).HasMaxLength(255);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.EntryId });
    }
}
