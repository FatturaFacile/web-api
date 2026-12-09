// <copyright file="TicketParticipantConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="TicketParticipant"/> to the Laravel table "adv_ticket_participants".
/// </summary>
public sealed class TicketParticipantConfiguration : IEntityTypeConfiguration<TicketParticipant>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<TicketParticipant> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_ticket_participants");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TicketId);
        _ = builder.Property(e => e.FullName).HasMaxLength(TicketParticipant.FullNameMaxLength).IsRequired();
        _ = builder.Property(e => e.IsMinor);
        _ = builder.Property(e => e.IsSigner);
        _ = builder.Property(e => e.BirthDate);
        _ = builder.Property(e => e.HeightCm).HasPrecision(5, 1);
        _ = builder.Property(e => e.WeightKg).HasPrecision(5, 1);
        _ = builder.Property(e => e.Size).HasMaxLength(PpeSizes.MaxLength);
        _ = builder.Property(e => e.FiscalCode).HasMaxLength(32);
        _ = builder.Property(e => e.Phone).HasMaxLength(Ticket.ContactPhoneMaxLength);
        _ = builder.Property(e => e.Email).HasMaxLength(Ticket.ContactEmailMaxLength);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Ticket>().WithMany().HasForeignKey(e => e.TicketId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TicketId);
    }
}
