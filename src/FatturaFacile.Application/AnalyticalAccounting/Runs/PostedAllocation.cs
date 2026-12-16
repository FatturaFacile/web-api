// <copyright file="PostedAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AnalyticalAccounting;

namespace FatturaFacile.Application.AnalyticalAccounting.Runs;

/// <summary>The entry that posts one allocation of a run, with its two lines.</summary>
/// <param name="Entry">The entry.</param>
/// <param name="Lines">The lines of the entry.</param>
public sealed record PostedAllocation(AnalyticalEntry Entry, IReadOnlyList<AnalyticalEntryLine> Lines);
