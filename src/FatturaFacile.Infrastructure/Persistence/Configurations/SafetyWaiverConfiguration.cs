// <copyright file="SafetyWaiverConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SafetyWaiver"/> to the Laravel table "adv_safety_waivers".
/// </summary>
public sealed class SafetyWaiverConfiguration : IEntityTypeConfiguration<SafetyWaiver>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SafetyWaiver> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_safety_waivers");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.TicketId);
        _ = builder.Property(e => e.SignerFullName).HasMaxLength(SafetyWaiver.SignerNameMaxLength).IsRequired();
        _ = builder.Property(e => e.SignerFiscalCode).HasMaxLength(32);
        _ = builder.Property(e => e.SignerPhone).HasMaxLength(Ticket.ContactPhoneMaxLength);
        _ = builder.Property(e => e.SignerEmail).HasMaxLength(Ticket.ContactEmailMaxLength);
        _ = builder.Property(e => e.SignerBirthDate);
        _ = builder.Property(e => e.SignerHeightCm).HasPrecision(5, 1);
        _ = builder.Property(e => e.SignerWeightKg).HasPrecision(5, 1);
        _ = builder.Property(e => e.SignatureData).IsRequired();
        _ = builder.Property(e => e.IpAddress).HasMaxLength(64);
        _ = builder.Property(e => e.UserAgent).HasMaxLength(500);
        _ = builder.Property(e => e.Locale).HasMaxLength(10).IsRequired();
        _ = builder.Property(e => e.WaiverVersionId).HasMaxLength(SafetyWaiver.VersionMaxLength).IsRequired();
        _ = builder.Property(e => e.AcceptedRules);
        _ = builder.Property(e => e.SignedAt);
        _ = builder.Property(e => e.BriefingCompletedAt);
        _ = builder.Property(e => e.BriefingInstructorId);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Ticket>().WithMany().HasForeignKey(e => e.TicketId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => e.TicketId);
    }
}
