// <copyright file="GetNcrQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Quality.EightD;
using FatturaFacile.Domain.QualityMaintenance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quality.Ncrs;

/// <summary>Handles <see cref="GetNcrQuery"/>.</summary>
/// <param name="book">The NCR book.</param>
/// <param name="links">The NCRs of the 8D reports.</param>
/// <param name="reports">The 8D reports.</param>
public sealed class GetNcrQueryHandler(NcrBook book, IRepository<QmcEightDNcr> links, IRepository<QmcEightDReport> reports) : IRequestHandler<GetNcrQuery, NcrDto>
{
    /// <inheritdoc />
    public Task<NcrDto> Handle(GetNcrQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static NcrEightDDto Describe(QmcEightDReport report) =>
        new(report.Id, report.Number, QualityEightDVocabulary.StatusOf(report.Status), "d" + report.CurrentDiscipline.ToString(CultureInfo.InvariantCulture));

    private async Task<NcrDto> HandleCoreAsync(GetNcrQuery request, CancellationToken cancellationToken)
    {
        var record = await book.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = record.Id;
        var ids = (await links.ListAsync(x => x.NcrId == id, cancellationToken).ConfigureAwait(false)).Select(x => x.EightDId).ToList();
        var found = await reports.ListAsync(x => ids.Contains(x.Id), cancellationToken).ConfigureAwait(false);
        List<NcrEightDDto> investigations = [.. found.OrderBy(x => x.Number, StringComparer.Ordinal).Select(Describe)];
        return book.Describe(record) with { EightD = investigations };
    }
}
