// <copyright file="WithholdingLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The reference data of the module.</summary>
/// <param name="Regimes">The regimes.</param>
/// <param name="CuCausals">The CU causals.</param>
/// <param name="ActivityTypes">The performer activities.</param>
/// <param name="EnasarcoMandates">The Enasarco mandates.</param>
/// <param name="Parameters">The statutory parameters.</param>
public sealed record WithholdingLookupsDto(
    IReadOnlyList<RecipientRegimeDto> Regimes,
    IReadOnlyList<string> CuCausals,
    IReadOnlyList<string> ActivityTypes,
    IReadOnlyList<string> EnasarcoMandates,
    WithholdingParametersDto Parameters);
