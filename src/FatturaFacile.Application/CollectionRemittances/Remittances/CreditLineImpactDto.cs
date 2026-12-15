// <copyright file="CreditLineImpactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CollectionRemittances.Remittances;

/// <summary>What a remittance does to its credit line.</summary>
/// <param name="CreditLineId">The line.</param>
/// <param name="Granted">The granted limit.</param>
/// <param name="UtilizedBefore">The used amount before.</param>
/// <param name="UtilizedAfter">The used amount after.</param>
/// <param name="AvailableAfter">The free amount after.</param>
/// <param name="PercentageAfter">The utilisation after.</param>
/// <param name="TrafficLight">The traffic light after.</param>
/// <param name="Exceeds">Whether the limit is exceeded.</param>
public sealed record CreditLineImpactDto(Guid CreditLineId, decimal Granted, decimal UtilizedBefore, decimal UtilizedAfter, decimal AvailableAfter, decimal PercentageAfter, string TrafficLight, bool Exceeds);
