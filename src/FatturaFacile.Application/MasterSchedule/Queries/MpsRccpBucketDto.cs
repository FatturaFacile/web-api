// <copyright file="MpsRccpBucketDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>The load of a work centre in a period.</summary>
/// <param name="PeriodStart">The first day.</param>
/// <param name="PeriodEnd">The last day.</param>
/// <param name="AvailableHours">The available hours.</param>
/// <param name="RequiredHours">The required hours.</param>
/// <param name="LoadPct">The load percentage.</param>
/// <param name="IsOverloaded">Whether it is overloaded.</param>
public sealed record MpsRccpBucketDto(DateOnly PeriodStart, DateOnly PeriodEnd, decimal AvailableHours, decimal RequiredHours, decimal LoadPct, bool IsOverloaded);
