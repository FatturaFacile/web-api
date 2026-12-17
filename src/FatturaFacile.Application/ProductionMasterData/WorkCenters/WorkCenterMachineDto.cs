// <copyright file="WorkCenterMachineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.WorkCenters;

/// <summary>A machine of a work center.</summary>
/// <param name="Id">The machine.</param>
/// <param name="MachineCode">The code.</param>
/// <param name="Name">The name.</param>
/// <param name="Status">The status.</param>
public sealed record WorkCenterMachineDto(Guid Id, string MachineCode, string Name, string Status);
