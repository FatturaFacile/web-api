// <copyright file="AssociationMeetingAttachmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations.Associations;

/// <summary>Maps <see cref="AssociationMeetingAttachment"/> to the assoc_meeting_attachments table.</summary>
public sealed class AssociationMeetingAttachmentConfiguration : IEntityTypeConfiguration<AssociationMeetingAttachment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<AssociationMeetingAttachment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("assoc_meeting_attachments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.Path).HasMaxLength(500).IsRequired();
        _ = builder.Property(e => e.OriginalName).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.MimeType).HasMaxLength(120);
        _ = builder.HasOne<AssociationMeeting>().WithMany().HasForeignKey(e => e.MeetingId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.MeetingId });
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
    }
}
