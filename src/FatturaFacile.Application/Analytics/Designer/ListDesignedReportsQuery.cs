// <copyright file="ListDesignedReportsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics.Designer;

/// <summary>The designed reports the caller sees.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListDesignedReportsQuery(GridRequest Grid) : IQuery<GridResult<DesignedReportDto>>;
