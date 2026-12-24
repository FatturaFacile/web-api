// <copyright file="TaxGaugesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The two threshold gauges.</summary>
/// <param name="Oss">EU OSS.</param>
/// <param name="ChMailOrder">Swiss mail order.</param>
public sealed record TaxGaugesDto(
    TaxGaugeDto Oss,
    TaxGaugeDto ChMailOrder);
