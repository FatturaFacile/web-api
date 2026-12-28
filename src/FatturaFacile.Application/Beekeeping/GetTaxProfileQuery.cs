// <copyright file="GetTaxProfileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// The tax profile of a country; an unknown country reads as Italy.
/// </summary>
/// <param name="Country">The country.</param>
public sealed record GetTaxProfileQuery(string? Country) : IQuery<TaxProfileDto>;
