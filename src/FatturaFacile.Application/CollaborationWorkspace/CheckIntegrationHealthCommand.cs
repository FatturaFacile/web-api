// <copyright file="CheckIntegrationHealthCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Checks that the stored credentials still work.</summary>
/// <param name="Id">The integration.</param>
public sealed record CheckIntegrationHealthCommand(Guid Id) : ICommand<WorkspaceIntegrationDto>;
