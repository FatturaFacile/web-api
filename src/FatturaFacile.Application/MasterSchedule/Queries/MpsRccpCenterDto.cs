// <copyright file="MpsRccpCenterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>The load series of a work centre.</summary>
/// <param name="WorkCenterId">The work centre.</param>
/// <param name="WorkCenterName">The name.</param>
/// <param name="PeakLoadPct">The highest load.</param>
/// <param name="OverloadedBuckets">The overloaded periods.</param>
/// <param name="Buckets">The series.</param>
public sealed record MpsRccpCenterDto(Guid WorkCenterId, string WorkCenterName, decimal PeakLoadPct, int OverloadedBuckets, IReadOnlyList<MpsRccpBucketDto> Buckets);
