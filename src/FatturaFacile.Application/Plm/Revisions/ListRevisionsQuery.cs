// <copyright file="ListRevisionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.Revisions;

/// <summary>Lists the revisions, the latest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="MfgItemId">The item.</param>
/// <param name="Status">The status.</param>
public sealed record ListRevisionsQuery(GridRequest Grid, string? MfgItemId, string? Status) : IQuery<GridResult<RevisionDto>>;
