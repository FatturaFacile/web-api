// <copyright file="ListFlatCentersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Lists the centers depth first, each with its depth and path.</summary>
/// <param name="ActiveOnly">Whether to keep the active centers only.</param>
public sealed record ListFlatCentersQuery(bool ActiveOnly) : IQuery<IReadOnlyList<CenterRowDto>>;
