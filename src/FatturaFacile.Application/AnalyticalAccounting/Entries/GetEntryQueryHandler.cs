// <copyright file="GetEntryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AnalyticalAccounting.Common;
using FatturaFacile.Domain.AnalyticalAccounting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Handles <see cref="GetEntryQuery"/>.</summary>
/// <param name="entries">The entries.</param>
/// <param name="entryLines">The lines of the entries.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetEntryQueryHandler(IRepository<AnalyticalEntry> entries, IRepository<AnalyticalEntryLine> entryLines, IMapper mapper)
    : IRequestHandler<GetEntryQuery, EntryDto>
{
    /// <inheritdoc/>
    public Task<EntryDto> Handle(GetEntryQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<EntryDto> HandleCoreAsync(GetEntryQuery request, CancellationToken cancellationToken)
    {
        var entry = await entries.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw AnalyticalErrors.EntryNotFound();
        var lines = await entryLines.ListAsync(l => l.AnalyticalEntryId == entry.Id, cancellationToken).ConfigureAwait(false);
        return EntryDtoFactory.Create(mapper, entry, lines);
    }
}
