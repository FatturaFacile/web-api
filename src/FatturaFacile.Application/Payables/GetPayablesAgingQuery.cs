// <copyright file="GetPayablesAgingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Gets the payables aging by supplier and bucket.
/// </summary>
/// <param name="Filter">The raw query string.</param>
public sealed record GetPayablesAgingQuery(PayablesAgingFilter Filter) : IQuery<PayablesAgingDto>;
