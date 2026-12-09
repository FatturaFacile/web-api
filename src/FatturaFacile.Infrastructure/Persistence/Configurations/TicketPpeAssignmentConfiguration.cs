// <copyright file="TicketPpeAssignmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TicketPpeAssignment"/> to the Laravel table "adv_ticket_ppe_assignments".
/// </summary>
public sealed class TicketPpeAssignmentConfiguration : IEntityTypeConfiguration<TicketPpeAssignment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TicketPpeAssignment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_ticket_ppe_assignments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TicketId);
        _ = builder.Property(e => e.ParticipantId);
        _ = builder.Property(e => e.PpeAssetId);
        _ = builder.Property(e => e.AssignedAt);
        _ = builder.Property(e => e.ReturnedAt);
        _ = builder.Property(e => e.UsageHours).HasPrecision(8, 2);
        _ = builder.Ignore(e => e.IsOpen);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Ticket>().WithMany().HasForeignKey(e => e.TicketId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<TicketParticipant>().WithMany().HasForeignKey(e => e.ParticipantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PpeAsset>().WithMany().HasForeignKey(e => e.PpeAssetId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TicketId, e.ReturnedAt });
        _ = builder.HasIndex(e => new { e.PpeAssetId, e.ReturnedAt });
    }
}
