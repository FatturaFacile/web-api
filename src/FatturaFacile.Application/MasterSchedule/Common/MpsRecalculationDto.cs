// <copyright file="MpsRecalculationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Common;

/// <summary>The figures of a recalculation.</summary>
/// <param name="Schedules">The item schedules.</param>
/// <param name="Buckets">The buckets.</param>
/// <param name="NegativePabBuckets">The buckets with a negative balance.</param>
/// <param name="BelowSafetyBuckets">The buckets below safety stock.</param>
/// <param name="OverloadedBuckets">The overloaded work centre buckets.</param>
public sealed record MpsRecalculationDto(int Schedules, int Buckets, int NegativePabBuckets, int BelowSafetyBuckets, int OverloadedBuckets);
