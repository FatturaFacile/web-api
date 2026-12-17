// <copyright file="CreateMachineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Creates a machine.</summary>
public sealed record CreateMachineCommand : MachineFields, ICommand<MachineDto>, ITransactionalRequest;
