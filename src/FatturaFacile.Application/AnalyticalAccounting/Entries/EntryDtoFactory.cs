// <copyright file="EntryDtoFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Entries;

/// <summary>Builds the representation of an entry together with its lines.</summary>
public static class EntryDtoFactory
{
    /// <summary>Maps an entry and its lines.</summary>
    /// <param name="mapper">The mapper.</param>
    /// <param name="entry">The entry.</param>
    /// <param name="lines">The lines of the entry, in any order.</param>
    /// <returns>The entry with its lines by line number.</returns>
    public static EntryDto Create(IMapper mapper, AnalyticalEntry entry, IEnumerable<AnalyticalEntryLine> lines)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        ArgumentNullException.ThrowIfNull(entry);
        ArgumentNullException.ThrowIfNull(lines);
        return mapper.Map<EntryDto>(entry) with
        {
            Lines = [.. lines.OrderBy(l => l.LineNumber).Select(mapper.Map<EntryLineDto>)],
        };
    }
}
