// <copyright file="RefreshKpiSnapshotsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>Calculates and stores the snapshots of a day for the active company.</summary>
/// <param name="Day">The day; yesterday when not given.</param>
public sealed record RefreshKpiSnapshotsCommand(DateOnly? Day = null) : ICommand<int>, ITransactionalRequest;
