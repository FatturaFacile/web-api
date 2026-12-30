// <copyright file="ListSnapshotsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>The snapshots of a saved query or of a dashboard, newest first.</summary>
/// <param name="Grid">The paging.</param>
/// <param name="SourceType">The source type.</param>
/// <param name="SourceId">The source.</param>
public sealed record ListSnapshotsQuery(GridRequest Grid, string? SourceType, Guid? SourceId) : IQuery<GridResult<SnapshotDto>>;
