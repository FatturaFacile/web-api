// <copyright file="ClmRadarDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// The cancellation notice radar: the contracts whose notice deadline is within 30, 60 or 90 days or has passed.
/// </summary>
/// <param name="AsOf">The day the radar was drawn for.</param>
/// <param name="OverdueObligationsCount">The number of obligations that are overdue.</param>
/// <param name="Buckets">The buckets by name, see "ClmRadarBuckets".</param>
public sealed record ClmRadarDto(DateOnly AsOf, int OverdueObligationsCount, IReadOnlyDictionary<string, ClmRadarBucketDto> Buckets);
