// <copyright file="GetVatRatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>Reads the VAT rates of the calculators.</summary>
/// <param name="OnDate">The day the rates must be in force; today when omitted.</param>
public sealed record GetVatRatesQuery(DateOnly? OnDate) : IRequest<VatRatesDto>;
