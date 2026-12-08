// <copyright file="GetFiscalStampDutyQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Queries;

/// <summary>
/// Gets the stamp duty of a document without VAT.
/// </summary>
/// <param name="Country">The country code.</param>
/// <param name="On">The supply date.</param>
/// <param name="Amount">The amount without VAT.</param>
/// <param name="Code">The rule code (validated, not used).</param>
public sealed record GetFiscalStampDutyQuery(string Country, string? On, string? Amount, string? Code) : IQuery<FiscalStampDutyDto>, IFiscalEngineQuery;
