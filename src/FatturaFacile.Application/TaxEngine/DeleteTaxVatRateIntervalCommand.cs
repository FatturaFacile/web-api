// <copyright file="DeleteTaxVatRateIntervalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxEngine;

/// <summary>Deletes a rate interval of a VAT code of the company.</summary>
/// <param name="IntervalId">The interval.</param>
public sealed record DeleteTaxVatRateIntervalCommand(Guid IntervalId) : IRequest;
