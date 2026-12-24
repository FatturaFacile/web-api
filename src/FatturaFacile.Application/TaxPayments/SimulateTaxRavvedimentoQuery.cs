// <copyright file="SimulateTaxRavvedimentoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Simulates a ravvedimento.</summary>
/// <param name="Input">The input.</param>
public sealed record SimulateTaxRavvedimentoQuery(TaxRavvedimentoInput Input) : IQuery<TaxRavvedimentoSimulationDto>;
