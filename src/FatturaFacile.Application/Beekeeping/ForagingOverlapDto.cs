// <copyright file="ForagingOverlapDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// Two apiaries whose foraging circles overlap.
/// </summary>
/// <param name="ApiaryId">The first apiary.</param>
/// <param name="OtherApiaryId">The second apiary.</param>
/// <param name="DistanceM">The distance in metres.</param>
/// <param name="OverlapPercent">The overlap depth as a percentage of the smaller diameter.</param>
public sealed record ForagingOverlapDto(Guid ApiaryId, Guid OtherApiaryId, double DistanceM, double OverlapPercent);
