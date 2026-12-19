// <copyright file="RosterShiftSwapRequestConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ShiftPlanning;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="RosterShiftSwapRequest"/> to the roster_shift_swap_requests table.</summary>
public sealed class RosterShiftSwapRequestConfiguration : IEntityTypeConfiguration<RosterShiftSwapRequest>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<RosterShiftSwapRequest> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("roster_shift_swap_requests");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.RequesterEmployeeId);
        _ = builder.Property(e => e.TargetPeerEmployeeId);
        _ = builder.Property(e => e.ShiftAssignmentId);
        _ = builder.Property(e => e.TargetShiftAssignmentId);
        _ = builder.Property(e => e.Status).HasMaxLength(32);
        _ = builder.Property(e => e.PeerRespondedAt);
        _ = builder.Property(e => e.ReviewedByUserId);
        _ = builder.Property(e => e.ReviewedAt);
        _ = builder.Property(e => e.RejectionReason).HasMaxLength(1000);
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.RequesterEmployeeId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.TargetPeerEmployeeId, e.Status });
        _ = builder.HasIndex(e => new { e.TenantId, e.ShiftAssignmentId });
    }
}
