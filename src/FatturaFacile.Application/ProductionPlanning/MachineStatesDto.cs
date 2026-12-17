// <copyright file="MachineStatesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>The machines by state with the alerts.</summary>
/// <param name="ByState">The count of each state.</param>
/// <param name="Alerts">The alerts.</param>
public sealed record MachineStatesDto(IReadOnlyDictionary<string, int> ByState, IReadOnlyList<MachineAlertDto> Alerts);
