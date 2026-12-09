// <copyright file="TicketLineConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TicketLine"/> to the Laravel table "adv_ticket_lines".
/// </summary>
public sealed class TicketLineConfiguration : IEntityTypeConfiguration<TicketLine>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TicketLine> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_ticket_lines");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TicketId);
        _ = builder.Property(e => e.Size).HasMaxLength(PpeSizes.MaxLength).IsRequired();
        _ = builder.Property(e => e.Quantity);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Ticket>().WithMany().HasForeignKey(e => e.TicketId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TicketId);
    }
}
