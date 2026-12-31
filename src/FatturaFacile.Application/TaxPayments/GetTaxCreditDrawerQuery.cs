// <copyright file="GetTaxCreditDrawerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Gets the credits that can be offset on a day, with their totals.</summary>
/// <param name="On">The day, "yyyy-MM-dd"; today when empty.</param>
public sealed record GetTaxCreditDrawerQuery(string? On) : IRequest<TaxCreditDrawerDto>;
