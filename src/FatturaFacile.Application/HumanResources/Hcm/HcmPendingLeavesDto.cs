// <copyright file="HcmPendingLeavesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Hcm;

/// <summary>The leave requests that wait for approval.</summary>
/// <param name="Count">How many wait.</param>
/// <param name="OldestDays">The days the oldest has waited.</param>
/// <param name="Items">The oldest requests.</param>
public sealed record HcmPendingLeavesDto(int Count, int OldestDays, IReadOnlyList<HcmPendingLeaveDto> Items);
