// <copyright file="GetFiscalWithholdingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// Gets the tax withheld at source on a gross amount.
/// </summary>
/// <param name="Country">The country code.</param>
/// <param name="On">The supply date.</param>
/// <param name="Amount">The gross amount.</param>
/// <param name="Code">The rule code; the usual one of the country when absent.</param>
public sealed record GetFiscalWithholdingQuery(string Country, string? On, string? Amount, string? Code) : IQuery<FiscalWithholdingDto>, IFiscalEngineQuery;
