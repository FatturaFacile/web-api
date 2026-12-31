// <copyright file="UpdateIntegrationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Chooses the channel of the company alerts.</summary>
/// <param name="Id">The integration.</param>
/// <param name="Input">The channel.</param>
public sealed record UpdateIntegrationCommand(Guid Id, UpdateIntegrationInput Input) : ICommand<WorkspaceIntegrationDto>;
