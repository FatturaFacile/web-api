// <copyright file="ListInflationIndicesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.SubscriptionBilling.Common;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Lists the recorded index values, latest month first, up to 240.
/// </summary>
/// <param name="IndexType">The index to keep; every index when null.</param>
public sealed record ListInflationIndicesQuery(string? IndexType) : IQuery<IReadOnlyList<InflationIndexDto>>;
