// <copyright file="AssociationMeetingAgendaItemConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>EF Core mapping of <see cref="AssociationMeetingAgendaItem"/>.</summary>
public sealed class AssociationMeetingAgendaItemConfiguration : IEntityTypeConfiguration<AssociationMeetingAgendaItem>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMeetingAgendaItem> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_meeting_agenda_items");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Title).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Decision).HasMaxLength(20).IsConcurrencyToken();
        _ = builder.HasOne<AssociationMeeting>().WithMany().HasForeignKey(e => e.MeetingId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.MeetingId });
        _ = builder.HasIndex(e => new { e.TenantId, e.ApplicationId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
