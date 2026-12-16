// <copyright file="ListRelatedCentersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Centers;

/// <summary>Lists the ancestors or the descendants of a center by code.</summary>
/// <param name="Id">The center.</param>
/// <param name="Descendants">True for the descendants, false for the ancestors.</param>
public sealed record ListRelatedCentersQuery(Guid Id, bool Descendants) : IQuery<IReadOnlyList<CenterRowDto>>;
