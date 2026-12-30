// <copyright file="WithholdingParametersDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The statutory parameters the screens show next to the simulator.</summary>
/// <param name="OccasionalInpsThreshold">The INPS threshold of occasional work.</param>
/// <param name="StampThreshold">The revenue stamp threshold.</param>
/// <param name="StampAmount">The revenue stamp.</param>
/// <param name="SportsExemptThreshold">The exempt sports income.</param>
/// <param name="SportsIrpefThreshold">The sports IRPEF threshold.</param>
/// <param name="SwissDeMinimis">The AVS de minimis wage.</param>
/// <param name="EnasarcoCeiling">The Enasarco ceiling by mandate.</param>
public sealed record WithholdingParametersDto(
    decimal OccasionalInpsThreshold,
    decimal StampThreshold,
    decimal StampAmount,
    decimal SportsExemptThreshold,
    decimal SportsIrpefThreshold,
    decimal SwissDeMinimis,
    IReadOnlyDictionary<string, decimal> EnasarcoCeiling);
