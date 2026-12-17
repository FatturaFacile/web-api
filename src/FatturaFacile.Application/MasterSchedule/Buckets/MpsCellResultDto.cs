// <copyright file="MpsCellResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;

namespace FatturaFacile.Application.MasterSchedule.Buckets;

/// <summary>The outcome of a cell edit.</summary>
/// <param name="Bucket">The bucket after the recalculation.</param>
/// <param name="Warnings">The warnings of the time fences.</param>
/// <param name="Summary">The recalculation.</param>
public sealed record MpsCellResultDto(MpsBucketDto Bucket, IReadOnlyList<string> Warnings, MpsRecalculationDto Summary);
