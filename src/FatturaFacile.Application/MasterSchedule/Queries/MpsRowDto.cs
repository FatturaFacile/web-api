// <copyright file="MpsRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>The rows of an item.</summary>
/// <param name="Schedule">The item schedule.</param>
/// <param name="Cells">The buckets.</param>
public sealed record MpsRowDto(MpsScheduleDto Schedule, IReadOnlyList<MpsBucketDto> Cells);
