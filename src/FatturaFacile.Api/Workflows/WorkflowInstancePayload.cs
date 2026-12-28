// <copyright file="WorkflowInstancePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Workflows.Instances;
using FluentValidation;

namespace FatturaFacile.Api.Workflows;

/// <summary>Reads the bodies of the instance and decision routes.</summary>
public static class WorkflowInstancePayload
{
    /// <summary>The body of a new instance.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public static Task<StartWorkflowInstanceCommand> ReadStartAsync(
        JsonElement body,
        IValidator<StartWorkflowInstanceCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var context = reader.ReadStructure(body, "context_snapshot");

        // An empty object is sent as an empty list by some clients.
        var empty = context.Value is { ValueKind: JsonValueKind.Array } list && list.GetArrayLength() == 0;
        var command = new StartWorkflowInstanceCommand
        {
            WorkflowCode = reader.ReadString(body, "workflow_code"),
            ApprovableType = reader.ReadString(body, "approvable_type"),
            ApprovableId = reader.ReadGuid(body, "approvable_id"),
            ContextJson = context.HasValue && !empty ? new Optional<string?>(context.Value?.GetRawText()) : default,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>The body of a decision.</summary>
    /// <param name="stepId">The step id.</param>
    /// <param name="body">The body.</param>
    /// <param name="request">The request.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public static Task<DecideWorkflowStepCommand> ReadDecisionAsync(
        Guid stepId,
        JsonElement body,
        HttpRequest request,
        IValidator<DecideWorkflowStepCommand> validator,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var reader = new JsonFieldReader();
        var signature = reader.ReadStructure(body, "signature_payload");
        var bodyKey = reader.ReadString(body, "idempotency_key");
        var command = new DecideWorkflowStepCommand
        {
            StepId = stepId,
            Decision = reader.ReadString(body, "decision"),
            Comment = reader.ReadString(body, "comment"),
            ReassignToUserId = reader.ReadGuid(body, "reassign_to_user_id"),
            SignaturePayloadJson = signature.HasValue ? new Optional<string?>(signature.Value?.GetRawText()) : default,
            BodyKey = bodyKey,
            // A header key is handled by the HTTP middleware; only a key sent in the body is left to the pipeline.
            IdempotencyKey = request.Headers.ContainsKey("Idempotency-Key") ? null : bodyKey.Value,
            IpAddress = request.HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserAgent = request.Headers.UserAgent.ToString(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
