// <copyright file="DeleteRollupVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ManufacturingCosting.Versions;

/// <summary>Deletes a simulated version.</summary>
/// <param name="Id">The version.</param>
public sealed record DeleteRollupVersionCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
