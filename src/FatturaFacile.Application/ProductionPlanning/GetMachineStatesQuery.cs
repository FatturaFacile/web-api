// <copyright file="GetMachineStatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionPlanning;

/// <summary>Reads the machine states.</summary>
public sealed record GetMachineStatesQuery : IQuery<MachineStatesDto>;
