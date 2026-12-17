// <copyright file="MachineAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>A machine in fault or under maintenance.</summary>
/// <param name="MachineId">The machine.</param>
/// <param name="MachineCode">The code.</param>
/// <param name="State">The state.</param>
/// <param name="Since">The last telemetry.</param>
public sealed record MachineAlertDto(Guid MachineId, string MachineCode, string State, DateTime? Since);
