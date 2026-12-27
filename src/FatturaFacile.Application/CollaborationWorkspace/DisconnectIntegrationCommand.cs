// <copyright file="DisconnectIntegrationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Disconnects a workspace.</summary>
/// <param name="Id">The integration.</param>
public sealed record DisconnectIntegrationCommand(Guid Id) : ICommand<bool>;
