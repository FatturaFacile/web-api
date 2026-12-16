// <copyright file="ListExclusionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.DebtCollection.Exclusions;

/// <summary>Lists the exclusions from dunning, newest first.</summary>
/// <param name="Filters">The filters.</param>
public sealed record ListExclusionsQuery(ExclusionFilters Filters) : IQuery<IReadOnlyList<ExclusionDto>>;
