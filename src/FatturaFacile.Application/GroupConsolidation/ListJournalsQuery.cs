// <copyright file="ListJournalsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Lists the journals of a perimeter.</summary>
/// <param name="PerimeterId">The perimeter.</param>
/// <param name="Phase">The phase to filter on.</param>
public sealed record ListJournalsQuery(Guid PerimeterId, string? Phase)
    : IQuery<IReadOnlyList<JournalDto>>;
