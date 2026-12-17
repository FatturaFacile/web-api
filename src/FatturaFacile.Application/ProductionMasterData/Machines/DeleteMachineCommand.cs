// <copyright file="DeleteMachineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ProductionMasterData.Machines;

/// <summary>Deletes a machine no routing operation prefers.</summary>
/// <param name="Id">The machine.</param>
public sealed record DeleteMachineCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
