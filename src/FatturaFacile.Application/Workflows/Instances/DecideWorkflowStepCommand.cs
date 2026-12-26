// <copyright file="DecideWorkflowStepCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Records the decision of an approver on a step.</summary>
public sealed record DecideWorkflowStepCommand : ICommand<WorkflowInstanceStepDto>, ITransactionalRequest, IIdempotentRequest
{
    /// <summary>Gets the step.</summary>
    public Guid StepId { get; init; }

    /// <summary>Gets the decision as sent.</summary>
    public Optional<string?> Decision { get; init; }

    /// <summary>Gets the comment.</summary>
    public Optional<string?> Comment { get; init; }

    /// <summary>Gets the member a step is handed to.</summary>
    public Optional<Guid?> ReassignToUserId { get; init; }

    /// <summary>Gets the signature payload, as JSON.</summary>
    public Optional<string?> SignaturePayloadJson { get; init; }

    /// <summary>Gets the key sent in the body.</summary>
    public Optional<string?> BodyKey { get; init; }

    /// <summary>Gets the key that makes a retry safe when it was sent in the body; the header is handled by the HTTP host.</summary>
    public string? IdempotencyKey { get; init; }

    /// <summary>Gets the client address.</summary>
    public string? IpAddress { get; init; }

    /// <summary>Gets the client agent.</summary>
    public string? UserAgent { get; init; }
}
