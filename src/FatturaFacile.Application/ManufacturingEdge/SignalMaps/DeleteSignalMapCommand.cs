// <copyright file="DeleteSignalMapCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>Deletes a signal mapping.</summary>
/// <param name="Id">The mapping.</param>
public sealed record DeleteSignalMapCommand(Guid Id) : ICommand<Unit>;
