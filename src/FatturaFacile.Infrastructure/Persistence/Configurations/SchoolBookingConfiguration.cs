// <copyright file="SchoolBookingConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>
/// Maps <see cref="SchoolBooking"/> to the Laravel table "adv_school_bookings".
/// </summary>
public sealed class SchoolBookingConfiguration : IEntityTypeConfiguration<SchoolBooking>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<SchoolBooking> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("adv_school_bookings");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CustomerContactId);
        _ = builder.Property(e => e.InstituteName).HasMaxLength(SchoolBooking.InstituteNameMaxLength).IsRequired();
        _ = builder.Property(e => e.MechanographicCode).HasMaxLength(SchoolBooking.MechanographicCodeMaxLength);
        _ = builder.Property(e => e.IpaOfficeCode).HasMaxLength(SchoolBooking.IpaOfficeCodeLength).IsRequired();
        _ = builder.Property(e => e.CigCode).HasMaxLength(SchoolBooking.CigCodeLength);
        _ = builder.Property(e => e.CupCode).HasMaxLength(SchoolBooking.CupCodeLength);
        _ = builder.Property(e => e.SplitPayment);
        _ = builder.Property(e => e.VisitDate);
        _ = builder.Property(e => e.StartTime).HasMaxLength(SchoolBooking.TimeMaxLength).IsRequired();
        _ = builder.Property(e => e.EndTime).HasMaxLength(SchoolBooking.TimeMaxLength).IsRequired();
        _ = builder.Property(e => e.PicnicReserved);
        _ = builder.Property(e => e.PayingStudents);
        _ = builder.Property(e => e.DisabledStudents);
        _ = builder.Property(e => e.AccompanyingTeachers);
        _ = builder.Property(e => e.FreeTeachers);
        _ = builder.Property(e => e.ChargedTeachers);
        _ = builder.Property(e => e.PicnicSeats);
        _ = builder.Property(e => e.TotalAmount).HasPrecision(12, 2);
        _ = builder.Property(e => e.VatRate).HasPrecision(5, 2);
        _ = builder.Property(e => e.Status).HasMaxLength(SchoolBookingStatuses.MaxLength).IsRequired();
        _ = builder.Property(e => e.InvoiceId).HasColumnName("fattura_invoice_id");
        _ = builder.Property(e => e.InvoiceNumber).HasColumnName("fattura_number").HasMaxLength(SchoolBooking.InvoiceNumberMaxLength);
        _ = builder.Property(e => e.InvoicedAt);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<Contact>().WithMany().HasForeignKey(e => e.CustomerContactId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasOne<Invoice>().WithMany().HasForeignKey(e => e.InvoiceId).OnDelete(DeleteBehavior.SetNull);
        _ = builder.HasIndex(e => new { e.TenantId, e.VisitDate });
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
    }
}
