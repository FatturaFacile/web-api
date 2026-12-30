// <copyright file="CompareSnapshotQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A snapshot of a saved query compared with today.</summary>
/// <param name="Id">The snapshot.</param>
public sealed record CompareSnapshotQuery(Guid Id) : IQuery<SnapshotComparisonDto>;
