// <copyright file="CreateEdgeGatewayCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ManufacturingEdge.Gateways;

/// <summary>Registers a gateway.</summary>
/// <param name="Name">The name.</param>
public sealed record CreateEdgeGatewayCommand(string? Name) : ICommand<EdgeGatewaySecretDto>;
