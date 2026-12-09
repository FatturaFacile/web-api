// <copyright file="QuoteSchoolBookingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.SchoolBookings;

/// <summary>
/// Handles <see cref="QuoteSchoolBookingQuery"/>.
/// </summary>
/// <param name="planner">Prices the trip.</param>
public sealed class QuoteSchoolBookingQueryHandler(SchoolBookingPlanner planner) : IRequestHandler<QuoteSchoolBookingQuery, SchoolQuoteDto>
{
    /// <inheritdoc/>
    public Task<SchoolQuoteDto> Handle(QuoteSchoolBookingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static int Read(string? text) =>
        string.IsNullOrWhiteSpace(text) ? 0 : int.Parse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);

    private async Task<SchoolQuoteDto> HandleCoreAsync(QuoteSchoolBookingQuery query, CancellationToken cancellationToken)
    {
        var ids = (query.WorkshopIds ?? []).Select(Guid.Parse);
        var workshops = await planner.ResolveWorkshopsAsync(ids, cancellationToken).ConfigureAwait(false);
        var quote = await planner.QuoteAsync(Read(query.PayingStudents), Read(query.DisabledStudents), Read(query.AccompanyingTeachers), workshops, cancellationToken).ConfigureAwait(false);
        return SchoolQuoteDto.From(quote);
    }
}
