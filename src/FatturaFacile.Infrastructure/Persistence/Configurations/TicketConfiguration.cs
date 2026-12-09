// <copyright file="TicketConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="Ticket"/> to the Laravel table "adv_tickets".
/// </summary>
public sealed class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_tickets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.SlotTemplateId);
        _ = builder.Property(e => e.BookingCode).HasMaxLength(Ticket.BookingCodeMaxLength).IsRequired();
        _ = builder.Property(e => e.PublicToken).HasMaxLength(Ticket.PublicTokenLength).IsRequired();
        _ = builder.Property(e => e.SlotDate);
        _ = builder.Property(e => e.StartTime).HasMaxLength(SlotTemplate.TimeMaxLength).IsRequired();
        _ = builder.Property(e => e.EndTime).HasMaxLength(SlotTemplate.TimeMaxLength).IsRequired();
        _ = builder.Property(e => e.WristbandColor).HasMaxLength(SlotTemplate.ColourMaxLength).IsRequired();
        _ = builder.Property(e => e.ContactName).HasMaxLength(Ticket.ContactNameMaxLength).IsRequired();
        _ = builder.Property(e => e.ContactEmail).HasMaxLength(Ticket.ContactEmailMaxLength);
        _ = builder.Property(e => e.ContactPhone).HasMaxLength(Ticket.ContactPhoneMaxLength);
        _ = builder.Property(e => e.Headcount);
        _ = builder.Property(e => e.PaymentStatus).HasMaxLength(PaymentStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.Status).HasMaxLength(TicketStatuses.MaxLength).IsRequired();
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<SlotTemplate>().WithMany().HasForeignKey(e => e.SlotTemplateId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => e.PublicToken).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.SlotDate, e.StartTime });
        _ = builder.HasIndex(e => new { e.TenantId, e.BookingCode });
    }
}
