// <copyright file="GetParallelSchedulesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>Compares the statutory and the tax depreciation of an asset over the years.</summary>
/// <param name="AssetId">The asset.</param>
/// <param name="PeriodType">The period type; an unknown one means yearly.</param>
/// <param name="Periods">The most periods compared; limited to 1 through 120.</param>
public sealed record GetParallelSchedulesQuery(Guid AssetId, string PeriodType, int Periods) : IQuery<ParallelScheduleDto>;
