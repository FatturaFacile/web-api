// <copyright file="GenerateSchoolInvoiceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.AdventureParks;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Handles <see cref="GenerateSchoolInvoiceCommand"/>: one line per workshop for the paying students and the charged teachers, the
/// free teachers as a line at zero price so the school sees them on the document, and the wording of the visit as notes.
/// </summary>
/// <param name="reader">Reads the booking.</param>
/// <param name="lines">The workshops of the bookings.</param>
/// <param name="workshops">The workshops of the catalogue.</param>
/// <param name="translator">The translator.</param>
/// <param name="invoices">The invoicing port.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class GenerateSchoolInvoiceCommandHandler(
    SchoolBookingReader reader,
    IRepository<SchoolBookingWorkshop> lines,
    IRepository<EducationalWorkshop> workshops,
    ITranslator translator,
    ISchoolInvoiceIssuer invoices,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<GenerateSchoolInvoiceCommand, SchoolBookingDto>
{
    private const string FallbackWorkshopName = "Workshop";

    /// <inheritdoc/>
    public Task<SchoolBookingDto> Handle(GenerateSchoolInvoiceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<SchoolBookingDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var booking = await reader.RequireAsync(id, cancellationToken).ConfigureAwait(false);
        booking.AssertInvoiceable();
        var language = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
        var invoiceLines = await BuildLinesAsync(booking, language, cancellationToken).ConfigureAwait(false);
        var wording = await translator.TranslateAsync(
            "adventure_parks.invoice.wording",
            locale: null,
            new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["institute"] = booking.InstituteName,
                ["date"] = booking.VisitDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                ["students"] = booking.PayingStudents,
            },
            cancellationToken).ConfigureAwait(false)
            ?? string.Create(CultureInfo.InvariantCulture, $"Educational farm visit of {booking.InstituteName} on {booking.VisitDate:yyyy-MM-dd}, {booking.PayingStudents} students.");
        var reference = await invoices.IssueAsync(booking, invoiceLines, wording, cancellationToken).ConfigureAwait(false);
        booking.MarkInvoiced(reference.InvoiceId, reference.InvoiceNumber, clock.UtcNow);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.FreshAsync(id, cancellationToken).ConfigureAwait(false);
    }

    private async Task<List<SchoolInvoiceLine>> BuildLinesAsync(SchoolBooking booking, string language, CancellationToken cancellationToken)
    {
        var bookingId = booking.Id;
        var rows = await lines.ListAsync(l => l.SchoolBookingId == bookingId, cancellationToken).ConfigureAwait(false);
        var ids = rows.Select(l => l.WorkshopId).Distinct().ToList();
        var catalogue = (await workshops.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(w => w.Id);
        var heads = booking.PayingStudents + booking.ChargedTeachers;
        var result = rows
            .Select(l => (Line: l, Name: catalogue.GetValueOrDefault(l.WorkshopId)?.LocalizedName(language) ?? FallbackWorkshopName, Code: catalogue.GetValueOrDefault(l.WorkshopId)?.Code ?? string.Empty))
            .OrderBy(x => x.Code, StringComparer.Ordinal)
            .ThenBy(x => x.Line.Id)
            .Select(x => new SchoolInvoiceLine($"{x.Name} - {booking.InstituteName}", heads, x.Line.UnitPrice, booking.VatRate))
            .ToList();
        if (booking.FreeTeachers > 0)
        {
            var free = await translator.TranslateAsync("adventure_parks.invoice.free_teachers", locale: null, parameters: null, cancellationToken).ConfigureAwait(false)
                ?? "Accompanying teachers (free of charge)";
            result.Add(new SchoolInvoiceLine(free, booking.FreeTeachers, 0m, booking.VatRate));
        }

        return result;
    }
}
