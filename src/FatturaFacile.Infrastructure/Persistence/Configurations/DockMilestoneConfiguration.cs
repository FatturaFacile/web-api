// <copyright file="DockMilestoneConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DockScheduling;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="DockMilestone"/>.</summary>
public sealed class DockMilestoneConfiguration : IEntityTypeConfiguration<DockMilestone>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<DockMilestone> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("dock_scheduling_milestones");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.BookingId);
        _ = builder.Property(e => e.Sequence);
        _ = builder.Property(e => e.Milestone).HasMaxLength(40);
        _ = builder.Property(e => e.OccurredAt);
        _ = builder.Property(e => e.PreviousHash).HasMaxLength(64);
        _ = builder.Property(e => e.Hash).HasMaxLength(64);
        _ = builder.Property(e => e.Context);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<DockBooking>().WithMany().HasForeignKey(e => e.BookingId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.BookingId, e.Sequence });
    }
}
