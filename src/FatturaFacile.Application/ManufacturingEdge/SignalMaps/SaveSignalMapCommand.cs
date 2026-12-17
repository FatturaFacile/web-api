// <copyright file="SaveSignalMapCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingEdge.SignalMaps;

/// <summary>Creates a mapping, or replaces the one with the given identifier.</summary>
/// <param name="Id">The mapping to replace, or null.</param>
/// <param name="Body">The fields.</param>
public sealed record SaveSignalMapCommand(Guid? Id, SignalMapBody Body) : ICommand<SignalMapDto>;
