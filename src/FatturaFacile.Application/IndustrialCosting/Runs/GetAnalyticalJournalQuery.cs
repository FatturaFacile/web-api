// <copyright file="GetAnalyticalJournalQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>Gets the analytical journal of a run.</summary>
/// <param name="Id">The run.</param>
public sealed record GetAnalyticalJournalQuery(Guid Id) : IQuery<IReadOnlyList<AnalyticalPostingDto>>;
