// <copyright file="UpdateMachineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Changes a machine.</summary>
public sealed record UpdateMachineCommand : MachineFields, ICommand<MachineDto>, ITransactionalRequest
{
    /// <summary>Gets the machine.</summary>
    public Guid Id { get; init; }
}
