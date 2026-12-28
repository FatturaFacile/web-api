// <copyright file="GetCensusDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Beekeeping;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Handles <see cref="GetCensusDocumentQuery"/>.
/// </summary>
/// <param name="declarations">The declarations.</param>
/// <param name="kit">The document support.</param>
public sealed class GetCensusDocumentQueryHandler(
    IRepository<CensusDeclaration> declarations,
    BeekeepingDocumentKit kit)
    : IRequestHandler<GetCensusDocumentQuery, BeekeepingFile>
{
    /// <inheritdoc/>
    public Task<BeekeepingFile> Handle(GetCensusDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BeekeepingFile> HandleCoreAsync(GetCensusDocumentQuery request, CancellationToken cancellationToken)
    {
        var census = await declarations.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw BeekeepingErrors.CensusNotFound();
        var rows = CensusViews.Snapshot(census)
            .Select(IReadOnlyList<string> (a) =>
            [
                a.Code + " " + a.Name,
                a.RegistryCode ?? string.Empty,
                a.Municipality ?? string.Empty,
                a.Hives.ToString(CultureInfo.InvariantCulture),
                a.Nuclei.ToString(CultureInfo.InvariantCulture),
            ])
            .ToList();
        var headers = await kit.TextsAsync(cancellationToken, "apiary", "registry_code", "municipality", "hives", "nuclei").ConfigureAwait(false);
        var total = await kit.TextAsync("total", cancellationToken).ConfigureAwait(false);
        var title = await kit.TextAsync(string.Equals(census.Country, "CH", StringComparison.Ordinal) ? "census_title_ch" : "census_title_it", cancellationToken).ConfigureAwait(false);
        var footer = string.Create(CultureInfo.InvariantCulture, $"{total}: {headers[3]} {census.TotalHives}, {headers[4]} {census.TotalNuclei}");
        return await kit
            .TableAsync(
                string.Create(CultureInfo.InvariantCulture, $"{title} {census.CensusYear}"),
                headers,
                rows,
                [footer],
                string.Create(CultureInfo.InvariantCulture, $"census-{census.Country}-{census.CensusYear}.pdf"),
                cancellationToken)
            .ConfigureAwait(false);
    }
}
