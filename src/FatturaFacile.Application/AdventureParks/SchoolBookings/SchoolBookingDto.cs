// <copyright file="SchoolBookingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AdventureParks;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// A school trip with its workshops, quote and invoice.
/// </summary>
/// <param name="Id">The booking.</param>
/// <param name="InstituteName">The institute.</param>
/// <param name="MechanographicCode">The mechanographic code.</param>
/// <param name="IpaOfficeCode">The IPA office code.</param>
/// <param name="CigCode">The CIG.</param>
/// <param name="CupCode">The CUP.</param>
/// <param name="SplitPayment">Whether the VAT is paid to the tax office.</param>
/// <param name="VisitDate">The day of the visit.</param>
/// <param name="StartTime">The start as "HH:mm".</param>
/// <param name="EndTime">The end as "HH:mm".</param>
/// <param name="Workshops">The workshops booked.</param>
/// <param name="PicnicReserved">Whether the picnic area is reserved.</param>
/// <param name="PicnicSeats">The seats of the picnic area.</param>
/// <param name="PayingStudents">The paying students.</param>
/// <param name="DisabledStudents">The students with a disability.</param>
/// <param name="AccompanyingTeachers">The accompanying teachers.</param>
/// <param name="FreeTeachers">The teachers who travel free.</param>
/// <param name="ChargedTeachers">The teachers who pay.</param>
/// <param name="TotalAmount">The total, VAT excluded.</param>
/// <param name="VatRate">The VAT rate in percent.</param>
/// <param name="Status">The state.</param>
/// <param name="CustomerContactId">The customer contact.</param>
/// <param name="FatturaInvoiceId">The invoice of the trip.</param>
/// <param name="FatturaNumber">The number of the invoice.</param>
/// <param name="InvoicedAt">When the invoice was generated.</param>
public sealed record SchoolBookingDto(
    Guid Id,
    string InstituteName,
    string? MechanographicCode,
    string IpaOfficeCode,
    string? CigCode,
    string? CupCode,
    bool SplitPayment,
    DateOnly VisitDate,
    string StartTime,
    string EndTime,
    IReadOnlyList<SchoolBookingWorkshopDto> Workshops,
    bool PicnicReserved,
    int PicnicSeats,
    int PayingStudents,
    int DisabledStudents,
    int AccompanyingTeachers,
    int FreeTeachers,
    int ChargedTeachers,
    decimal TotalAmount,
    decimal VatRate,
    string Status,
    Guid? CustomerContactId,
    Guid? FatturaInvoiceId,
    string? FatturaNumber,
    DateTime? InvoicedAt)
{
    /// <summary>Builds the booking.</summary>
    /// <param name="booking">The stored booking.</param>
    /// <param name="workshops">Its workshops.</param>
    /// <returns>The booking.</returns>
    public static SchoolBookingDto From(SchoolBooking booking, IReadOnlyList<SchoolBookingWorkshopDto> workshops)
    {
        ArgumentNullException.ThrowIfNull(booking);
        ArgumentNullException.ThrowIfNull(workshops);
        return new SchoolBookingDto(
            booking.Id,
            booking.InstituteName,
            booking.MechanographicCode,
            booking.IpaOfficeCode,
            booking.CigCode,
            booking.CupCode,
            booking.SplitPayment,
            booking.VisitDate,
            booking.StartTime,
            booking.EndTime,
            workshops,
            booking.PicnicReserved,
            booking.PicnicSeats,
            booking.PayingStudents,
            booking.DisabledStudents,
            booking.AccompanyingTeachers,
            booking.FreeTeachers,
            booking.ChargedTeachers,
            booking.TotalAmount,
            booking.VatRate,
            booking.Status,
            booking.CustomerContactId,
            booking.InvoiceId,
            booking.InvoiceNumber,
            booking.InvoicedAt);
    }
}
