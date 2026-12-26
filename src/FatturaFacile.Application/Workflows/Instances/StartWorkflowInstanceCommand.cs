// <copyright file="StartWorkflowInstanceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Asks for the approval of a document.</summary>
public sealed record StartWorkflowInstanceCommand : ICommand<WorkflowInstanceDto>, ITransactionalRequest
{
    /// <summary>Gets the definition code.</summary>
    public Optional<string?> WorkflowCode { get; init; }

    /// <summary>Gets the subject type.</summary>
    public Optional<string?> ApprovableType { get; init; }

    /// <summary>Gets the document.</summary>
    public Optional<Guid?> ApprovableId { get; init; }

    /// <summary>Gets the condition context, as a JSON object.</summary>
    public Optional<string?> ContextJson { get; init; }
}
