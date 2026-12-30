// <copyright file="GetSnapshotQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>A snapshot with its figures.</summary>
/// <param name="Id">The snapshot.</param>
public sealed record GetSnapshotQuery(Guid Id) : IQuery<SnapshotDto>;
