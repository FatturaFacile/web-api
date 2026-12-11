// <copyright file="CycleCountRunDueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.CountPlans;

/// <summary>
/// The outcome of running the due cycle count plans.
/// </summary>
/// <param name="Opened">The number of count sessions opened.</param>
public sealed record CycleCountRunDueDto(int Opened);
