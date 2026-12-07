// <copyright file="ListUsTaxJurisdictionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Lists the sales tax jurisdictions of the tenant with their rates, by state and code, optionally of one state (Laravel
/// "UsTaxController@jurisdictions").
/// </summary>
/// <param name="State">The state code to keep, or <see langword="null"/> for every state.</param>
public sealed record ListUsTaxJurisdictionsQuery(string? State = null) : IQuery<IReadOnlyList<UsTaxJurisdictionDto>>;
