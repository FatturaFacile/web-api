// <copyright file="RevokeWorkflowDelegationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Delegations;

/// <summary>Revokes an own delegation.</summary>
/// <param name="Id">The delegation.</param>
public sealed record RevokeWorkflowDelegationCommand(Guid Id) : ICommand<bool>;
