// <copyright file="ListRpSnapshotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Lists the weekly capacity snapshots of a window.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Window">The window: from (the current week when absent), to (eleven weeks later when absent) and employees.</param>
public sealed record ListRpSnapshotsQuery(GridRequest Grid, RpWindow Window) : IQuery<GridResult<RpSnapshotDto>>;
