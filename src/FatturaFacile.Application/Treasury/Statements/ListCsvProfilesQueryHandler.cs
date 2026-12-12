// <copyright file="ListCsvProfilesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Handles <see cref="ListCsvProfilesQuery"/>.
/// </summary>
/// <param name="profiles">The profiles.</param>
public sealed class ListCsvProfilesQueryHandler(IRepository<StatementCsvProfile> profiles)
    : IRequestHandler<ListCsvProfilesQuery, IReadOnlyList<CsvProfileDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CsvProfileDto>> Handle(ListCsvProfilesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<CsvProfileDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var stored = await profiles.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return [.. stored.OrderBy(p => p.Name, StringComparer.Ordinal).Select(CsvProfilePresenter.Present)];
    }
}
