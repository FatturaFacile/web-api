// <copyright file="PortalAppointmentConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Portal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="PortalAppointment"/> to "appointments".
/// </summary>
public sealed class PortalAppointmentConfiguration : IEntityTypeConfiguration<PortalAppointment>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<PortalAppointment> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("appointments");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.ContactId).IsRequired();
        _ = builder.Property(e => e.AppointmentNumber).HasMaxLength(PortalAppointment.ShortTextMaxLength).IsRequired();
        _ = builder.Property(e => e.Title).HasMaxLength(PortalAppointment.ShortTextMaxLength).IsRequired();
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.StartsAt).IsRequired();
        _ = builder.Property(e => e.EndsAt);
        _ = builder.Property(e => e.AllDay);
        _ = builder.Property(e => e.Address).HasMaxLength(PortalAppointment.ShortTextMaxLength);
        _ = builder.Property(e => e.CustomerNotes);
        _ = builder.Property(e => e.StatusCode).HasMaxLength(PortalAppointment.ShortTextMaxLength);
        _ = builder.Property(e => e.TechniciansJson);
        _ = builder.Property(e => e.IsPortalVisible);
        _ = builder.Property(e => e.CancelledAt);
        _ = builder.Ignore(e => e.IsCancelled);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasIndex(e => new { e.TenantId, e.ContactId, e.StartsAt });
    }
}
