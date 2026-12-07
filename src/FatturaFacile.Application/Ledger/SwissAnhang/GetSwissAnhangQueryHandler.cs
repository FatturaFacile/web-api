// <copyright file="GetSwissAnhangQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Statements;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.SwissAnhang;

/// <summary>
/// Handles <see cref="GetSwissAnhangQuery"/>: an unknown fiscal year is a 404; a year without saved notes shows the defaults.
/// </summary>
/// <param name="calendar">The fiscal calendar lookups.</param>
/// <param name="notes">The notes repository.</param>
public sealed class GetSwissAnhangQueryHandler(StatementCalendar calendar, IRepository<SwissStatutoryNote> notes)
    : IRequestHandler<GetSwissAnhangQuery, SwissAnhangDto>
{
    /// <inheritdoc/>
    public Task<SwissAnhangDto> Handle(GetSwissAnhangQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SwissAnhangDto> HandleCoreAsync(GetSwissAnhangQuery query, CancellationToken cancellationToken)
    {
        var year = await calendar.YearAsync(query.FiscalYearId, cancellationToken).ConfigureAwait(false);
        var yearId = year.Id;
        var note = (await notes.ListAsync(n => n.FiscalYearId == yearId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return note is null ? SwissAnhangDto.Defaults(yearId) : SwissAnhangDto.From(note);
    }
}
