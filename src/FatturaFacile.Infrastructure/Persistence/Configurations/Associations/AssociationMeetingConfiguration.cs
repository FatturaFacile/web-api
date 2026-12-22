// <copyright file="AssociationMeetingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>
/// Maps <see cref="AssociationMeeting"/> to the assoc_meetings table.
/// </summary>
public sealed class AssociationMeetingConfiguration : IEntityTypeConfiguration<AssociationMeeting>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMeeting> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_meetings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Body).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.BodyName).HasMaxLength(255);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Location).HasMaxLength(255);
        _ = builder.Property(e => e.OnlineUrl).HasMaxLength(500);
        _ = builder.Property(e => e.Status).HasMaxLength(20).IsRequired();
        _ = builder.Property(e => e.FirstCallQuorumPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.SecondCallQuorumPercent).HasPrecision(5, 2);
        _ = builder.Property(e => e.HeldOnCall).HasMaxLength(10);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.Body, e.ScheduledAt });
    }
}
