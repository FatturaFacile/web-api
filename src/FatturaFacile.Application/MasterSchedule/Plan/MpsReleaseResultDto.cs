// <copyright file="MpsReleaseResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Queries;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>The outcome of a release.</summary>
/// <param name="ReleasedBuckets">The buckets handed to MRP.</param>
/// <param name="ReleasedQuantity">The quantity.</param>
/// <param name="ReleasedItems">The items.</param>
/// <param name="Validation">The findings.</param>
public sealed record MpsReleaseResultDto(int ReleasedBuckets, decimal ReleasedQuantity, int ReleasedItems, MpsReleaseValidationDto Validation);
