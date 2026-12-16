// <copyright file="GetContributionMarginQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Abc;

/// <summary>Gets the contribution margin statement.</summary>
/// <param name="GroupBy">"product" (default), "family" or "customer".</param>
/// <param name="From">The first day of storage, "yyyy-MM-dd".</param>
/// <param name="To">The last day of storage, "yyyy-MM-dd".</param>
public sealed record GetContributionMarginQuery(string GroupBy, string? From, string? To) : IQuery<IReadOnlyList<ContributionMarginDto>>;
