// <copyright file="ListFiscalCountriesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// Lists the countries with a fiscal engine.
/// </summary>
public sealed record ListFiscalCountriesQuery : IQuery<IReadOnlyList<string>>;
