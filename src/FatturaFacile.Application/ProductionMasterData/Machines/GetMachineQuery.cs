// <copyright file="GetMachineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Reads a machine.</summary>
/// <param name="Id">The machine.</param>
public sealed record GetMachineQuery(Guid Id) : IQuery<MachineDto>;
