// <copyright file="SchoolBooking.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// A school trip booked by a public institute: workshops, picnic seats, free accompanying teachers and the electronic invoice to the
/// public administration (split payment, CIG and CUP, IPA office code). The life cycle is DRAFT, CONFIRMED, COMPLETED, INVOICED and an
/// invoiced booking is never changed again.
/// </summary>
public sealed class SchoolBooking : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest institute name.</summary>
    public const int InstituteNameMaxLength = 200;

    /// <summary>Longest mechanographic code.</summary>
    public const int MechanographicCodeMaxLength = 20;

    /// <summary>Length of the IPA office code (Codice Univoco Ufficio).</summary>
    public const int IpaOfficeCodeLength = 6;

    /// <summary>Length of the CIG.</summary>
    public const int CigCodeLength = 10;

    /// <summary>Length of the CUP.</summary>
    public const int CupCodeLength = 15;

    /// <summary>Longest stored time.</summary>
    public const int TimeMaxLength = 5;

    /// <summary>Longest invoice number kept on the booking.</summary>
    public const int InvoiceNumberMaxLength = 50;

    /// <summary>
    /// Initializes a new instance of the <see cref="SchoolBooking"/> class.
    /// </summary>
    /// <param name="instituteName">The institute.</param>
    /// <param name="ipaOfficeCode">The IPA office code of the institute.</param>
    /// <param name="visitDate">The day of the visit.</param>
    /// <param name="startTime">The start as "HH:mm".</param>
    /// <param name="endTime">The end as "HH:mm".</param>
    /// <param name="payingStudents">The paying students.</param>
    public SchoolBooking(string instituteName, string ipaOfficeCode, DateOnly visitDate, string startTime, string endTime, int payingStudents)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(instituteName);
        ArgumentException.ThrowIfNullOrWhiteSpace(ipaOfficeCode);
        ArgumentException.ThrowIfNullOrWhiteSpace(startTime);
        ArgumentException.ThrowIfNullOrWhiteSpace(endTime);
        InstituteName = instituteName;
        IpaOfficeCode = ipaOfficeCode;
        VisitDate = visitDate;
        StartTime = startTime;
        EndTime = endTime;
        PayingStudents = payingStudents;
    }

    private SchoolBooking()
    {
        InstituteName = string.Empty;
        IpaOfficeCode = string.Empty;
        StartTime = string.Empty;
        EndTime = string.Empty;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the customer contact the invoice goes to.</summary>
    public Guid? CustomerContactId { get; set; }

    /// <summary>Gets or sets the institute.</summary>
    public string InstituteName { get; set; }

    /// <summary>Gets or sets the mechanographic code of the institute.</summary>
    public string? MechanographicCode { get; set; }

    /// <summary>Gets or sets the IPA office code (the destination code of the invoice).</summary>
    public string IpaOfficeCode { get; set; }

    /// <summary>Gets or sets the CIG.</summary>
    public string? CigCode { get; set; }

    /// <summary>Gets or sets the CUP.</summary>
    public string? CupCode { get; set; }

    /// <summary>Gets or sets a value indicating whether the VAT is paid to the tax office (split payment).</summary>
    public bool SplitPayment { get; set; } = true;

    /// <summary>Gets or sets the day of the visit.</summary>
    public DateOnly VisitDate { get; set; }

    /// <summary>Gets or sets the start as "HH:mm".</summary>
    public string StartTime { get; set; }

    /// <summary>Gets or sets the end as "HH:mm".</summary>
    public string EndTime { get; set; }

    /// <summary>Gets or sets a value indicating whether the picnic area is reserved.</summary>
    public bool PicnicReserved { get; set; }

    /// <summary>Gets or sets the paying students.</summary>
    public int PayingStudents { get; set; }

    /// <summary>Gets or sets the students with a disability, who do not pay.</summary>
    public int DisabledStudents { get; set; }

    /// <summary>Gets or sets the accompanying teachers.</summary>
    public int AccompanyingTeachers { get; set; }

    /// <summary>Gets the teachers who travel free.</summary>
    public int FreeTeachers { get; private set; }

    /// <summary>Gets the teachers who pay like a student.</summary>
    public int ChargedTeachers { get; private set; }

    /// <summary>Gets the seats of the picnic area the group needs.</summary>
    public int PicnicSeats { get; private set; }

    /// <summary>Gets the total of the trip, VAT excluded.</summary>
    public decimal TotalAmount { get; private set; }

    /// <summary>Gets or sets the VAT rate of the invoice in percent.</summary>
    public decimal VatRate { get; set; } = AdventureParksDefaults.SchoolVatRate;

    /// <summary>Gets the state, one of <see cref="SchoolBookingStatuses"/>.</summary>
    public string Status { get; private set; } = SchoolBookingStatuses.Draft;

    /// <summary>Gets the invoice generated for the trip.</summary>
    public Guid? InvoiceId { get; private set; }

    /// <summary>Gets the number of the invoice generated for the trip.</summary>
    public string? InvoiceNumber { get; private set; }

    /// <summary>Gets when the invoice was generated.</summary>
    public DateTime? InvoicedAt { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Stores the result of the quote: free and charged teachers, picnic seats and total.</summary>
    /// <param name="quote">The quote.</param>
    public void ApplyQuote(SchoolQuote quote)
    {
        ArgumentNullException.ThrowIfNull(quote);
        FreeTeachers = quote.FreeTeachers;
        ChargedTeachers = quote.ChargedTeachers;
        PicnicSeats = quote.PicnicSeats;
        TotalAmount = quote.TotalAmount;
    }

    /// <summary>Checks that the booking can still be changed.</summary>
    /// <exception cref="AdventureParksRuleException">The booking is invoiced.</exception>
    public void AssertEditable()
    {
        if (string.Equals(Status, SchoolBookingStatuses.Invoiced, StringComparison.Ordinal))
        {
            throw new AdventureParksRuleException("already_invoiced", "An invoiced booking cannot be changed.");
        }
    }

    /// <summary>Checks that the booking can be deleted: only a draft can.</summary>
    /// <exception cref="AdventureParksRuleException">The booking is not a draft.</exception>
    public void AssertDeletable()
    {
        if (!string.Equals(Status, SchoolBookingStatuses.Draft, StringComparison.Ordinal))
        {
            throw new AdventureParksRuleException(
                "booking_locked",
                "Only a draft booking can be deleted.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = Status });
        }
    }

    /// <summary>Confirms a draft booking.</summary>
    /// <exception cref="AdventureParksRuleException">The booking is not a draft.</exception>
    public void Confirm() => Move(SchoolBookingStatuses.Draft, SchoolBookingStatuses.Confirmed, "Only a draft booking can be confirmed.");

    /// <summary>Completes a confirmed booking after the visit.</summary>
    /// <exception cref="AdventureParksRuleException">The booking is not confirmed.</exception>
    public void Complete() => Move(SchoolBookingStatuses.Confirmed, SchoolBookingStatuses.Completed, "Only a confirmed booking can be completed.");

    /// <summary>Checks that the invoice can be generated: once, for a confirmed or completed booking.</summary>
    /// <exception cref="AdventureParksRuleException">The booking is invoiced already or still a draft.</exception>
    public void AssertInvoiceable()
    {
        if (string.Equals(Status, SchoolBookingStatuses.Invoiced, StringComparison.Ordinal))
        {
            throw new AdventureParksRuleException(
                "already_invoiced",
                "The booking has already been invoiced.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["invoice_id"] = InvoiceId });
        }

        if (string.Equals(Status, SchoolBookingStatuses.Draft, StringComparison.Ordinal))
        {
            throw new AdventureParksRuleException("booking_not_confirmed", "Confirm the booking before invoicing it.");
        }
    }

    /// <summary>Records the invoice generated for the trip.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="invoiceNumber">The number of the invoice.</param>
    /// <param name="at">When it was generated.</param>
    /// <exception cref="AdventureParksRuleException">The booking cannot be invoiced.</exception>
    public void MarkInvoiced(Guid invoiceId, string invoiceNumber, DateTime at)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(invoiceNumber);
        AssertInvoiceable();
        Status = SchoolBookingStatuses.Invoiced;
        InvoiceId = invoiceId;
        InvoiceNumber = invoiceNumber;
        InvoicedAt = at;
    }

    private void Move(string expected, string target, string message)
    {
        if (!string.Equals(Status, expected, StringComparison.Ordinal))
        {
            throw new AdventureParksRuleException(
                "adventure_parks_invalid_transition",
                message,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = Status, ["to"] = target });
        }

        Status = target;
    }
}
