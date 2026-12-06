// <copyright file="ListProvisionPostingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Lists the latest provision postings (Laravel "BadDebtProvisionPostingService::history"): the most recent day first, at
/// most <see cref="Limit"/> of them.
/// </summary>
public sealed record ListProvisionPostingsQuery : IQuery<IReadOnlyList<ProvisionPostingDto>>
{
    /// <summary>The number of postings returned.</summary>
    public const int Limit = 100;
}
