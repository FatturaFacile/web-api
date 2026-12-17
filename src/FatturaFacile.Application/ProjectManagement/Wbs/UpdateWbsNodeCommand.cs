// <copyright file="UpdateWbsNodeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Wbs;

/// <summary>Changes or moves a node of the WBS.</summary>
public sealed record UpdateWbsNodeCommand : WbsNodeFields, ICommand<WbsNodeDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the node.</summary>
    public Guid NodeId { get; init; }
}
