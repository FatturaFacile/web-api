// <copyright file="CalculateVatQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>Calculates VAT; nothing is stored.</summary>
/// <param name="Input">The amounts.</param>
public sealed record CalculateVatQuery(VatCalculatorInput Input) : IRequest<VatCalculationDto>;
