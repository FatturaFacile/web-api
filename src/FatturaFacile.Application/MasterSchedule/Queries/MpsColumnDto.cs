// <copyright file="MpsColumnDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>A bucket column of the matrix.</summary>
/// <param name="Index">The position.</param>
/// <param name="PeriodStart">The first day.</param>
/// <param name="PeriodEnd">The last day.</param>
/// <param name="WorkingDays">The working days.</param>
/// <param name="TimeFenceZone">The zone.</param>
public sealed record MpsColumnDto(int Index, DateOnly PeriodStart, DateOnly PeriodEnd, int WorkingDays, string TimeFenceZone);
