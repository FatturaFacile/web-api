// <copyright file="SssSectorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// A flat rate (Saldosteuersatz) sector ("GET /api/v1/swiss-vat/sss-sectors").
/// </summary>
/// <param name="Code">The code of the sector.</param>
/// <param name="Name">The name of the sector.</param>
/// <param name="RatePercent">The flat rate in percent.</param>
public sealed record SssSectorDto(string Code, string Name, [property: FixedScaleDecimal(2)] decimal RatePercent);
