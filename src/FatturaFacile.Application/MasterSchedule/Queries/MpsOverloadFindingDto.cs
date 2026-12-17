// <copyright file="MpsOverloadFindingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterSchedule.Queries;

/// <summary>An overloaded period with receipts.</summary>
/// <param name="WorkCenterId">The work centre.</param>
/// <param name="WorkCenterName">The name.</param>
/// <param name="PeriodStart">The first day.</param>
/// <param name="LoadPct">The load percentage.</param>
public sealed record MpsOverloadFindingDto(Guid WorkCenterId, string WorkCenterName, DateOnly PeriodStart, decimal LoadPct);
