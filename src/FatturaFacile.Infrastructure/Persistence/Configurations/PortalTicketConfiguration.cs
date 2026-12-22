// <copyright file="PortalTicketConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalTicket"/> to "portal_tickets".
/// </summary>
public sealed class PortalTicketConfiguration : IEntityTypeConfiguration<PortalTicket>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalTicket> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portal_tickets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId).IsRequired();
        _ = builder.Property(e => e.Subject).HasMaxLength(PortalTicket.SubjectMaxLength).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(PortalTicket.StatusMaxLength).IsRequired();
        _ = builder.Property(e => e.TicketNumber).HasMaxLength(PortalTicket.StatusMaxLength);
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.Priority).HasMaxLength(PortalTicket.StatusMaxLength).IsRequired();
        _ = builder.Property(e => e.Kind).HasMaxLength(PortalTicket.StatusMaxLength);
        _ = builder.Property(e => e.RelatedJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId });
    }
}
