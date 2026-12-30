// <copyright file="LinkIdentityCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Links the personal account of the member.</summary>
/// <param name="Input">The platform, code and state.</param>
public sealed record LinkIdentityCommand(LinkIdentityInput Input) : ICommand<WorkspaceIdentityDto>;
