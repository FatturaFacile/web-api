// <copyright file="CreateWbsNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Adds a node to the WBS.</summary>
public sealed record CreateWbsNodeCommand : WbsNodeFields, ICommand<WbsNodeDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }
}
