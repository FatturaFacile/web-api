// <copyright file="MpsRccpDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>The rough-cut capacity summary.</summary>
/// <param name="WorkCenters">The work centres.</param>
/// <param name="OverloadedBuckets">The overloaded periods.</param>
/// <param name="GeneratedAt">The recalculation time.</param>
public sealed record MpsRccpDto(IReadOnlyList<MpsRccpCenterDto> WorkCenters, int OverloadedBuckets, DateTime? GeneratedAt);
