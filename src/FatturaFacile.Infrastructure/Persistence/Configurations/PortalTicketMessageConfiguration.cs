// <copyright file="PortalTicketMessageConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalTicketMessage"/> to "portal_ticket_messages".
/// </summary>
public sealed class PortalTicketMessageConfiguration : IEntityTypeConfiguration<PortalTicketMessage>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalTicketMessage> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("portal_ticket_messages");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TicketId).IsRequired();
        _ = builder.Property(e => e.AuthorType).HasMaxLength(PortalTicketMessage.ShortTextMaxLength).IsRequired();
        _ = builder.Property(e => e.AuthorName).HasMaxLength(PortalTicketMessage.ShortTextMaxLength);
        _ = builder.Property(e => e.Message).IsRequired();
        _ = builder.Property(e => e.IsInternal).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<PortalTicket>().WithMany().HasForeignKey(e => e.TicketId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.TicketId });
    }
}
