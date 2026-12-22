// <copyright file="AssistantPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Assistant.Commands;
using FluentValidation;

namespace FatturaFacile.Api.Assistant;

/// <summary>
/// Parses JSON request bodies for the Assistant endpoints.
/// </summary>
public static class AssistantPayload
{
    /// <summary>
    /// Reads and validates <see cref="AskAssistantCommand"/> from the request JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AskAssistantCommand> AskAsync(
        JsonElement body,
        IValidator<AskAssistantCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AskAssistantCommand(
            reader.ReadString(body, "question").Value ?? string.Empty,
            reader.ReadGuid(body, "thread_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads and validates <see cref="RateAssistantLogCommand"/> from the request JSON body.
    /// </summary>
    /// <param name="logId">The log identifier from the route.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RateAssistantLogCommand> FeedbackAsync(
        Guid logId,
        JsonElement body,
        IValidator<RateAssistantLogCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RateAssistantLogCommand(
            logId,
            reader.ReadString(body, "rating").Value ?? string.Empty,
            reader.ReadString(body, "comment").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
