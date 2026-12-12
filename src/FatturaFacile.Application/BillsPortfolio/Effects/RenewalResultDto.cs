// <copyright file="RenewalResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>The outcome of a renewal.</summary>
/// <param name="Original">The renewed effect.</param>
/// <param name="Renewal">The new effect.</param>
public sealed record RenewalResultDto(EffectDto Original, EffectDto Renewal);
