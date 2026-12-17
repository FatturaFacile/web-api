// <copyright file="QualityAnalysisPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Analyses;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the root cause analysis routes.</summary>
public static class QualityAnalysisPayload
{
    /// <summary>Reads the body of a new analysis.</summary>
    /// <param name="nonconformityId">The non-conformity.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRcaAnalysisCommand> CreationAsync(Guid nonconformityId, JsonElement body, IValidator<CreateRcaAnalysisCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRcaAnalysisCommand
        {
            NonconformityId = nonconformityId,
            Method = reader.ReadString(body, "method"),
            ProblemStatement = reader.ReadString(body, "problem_statement"),
            RootCause = reader.ReadString(body, "root_cause"),
            VerificationNotes = reader.ReadString(body, "verification_notes"),
            Content = reader.ReadStructure(body, "content"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The analysis.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRcaAnalysisCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateRcaAnalysisCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateRcaAnalysisCommand
        {
            Id = id,
            ProblemStatement = reader.ReadString(body, "problem_statement"),
            RootCause = reader.ReadString(body, "root_cause"),
            VerificationNotes = reader.ReadString(body, "verification_notes"),
            Content = reader.ReadStructure(body, "content"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a conclusion.</summary>
    /// <param name="id">The analysis.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConcludeRcaAnalysisCommand> ConclusionAsync(Guid id, JsonElement body, IValidator<ConcludeRcaAnalysisCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConcludeRcaAnalysisCommand { Id = id, RootCause = reader.ReadString(body, "root_cause") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
