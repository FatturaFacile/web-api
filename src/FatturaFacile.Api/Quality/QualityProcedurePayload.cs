// <copyright file="QualityProcedurePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Quality.Procedures;
using FluentValidation;

namespace FatturaFacile.Api.Quality;

/// <summary>Reads the bodies of the procedure requests.</summary>
public static class QualityProcedurePayload
{
    /// <summary>Reads the body of a creation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateProcedureCommand> CreationAsync(JsonElement body, IValidator<CreateProcedureCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateProcedureCommand
        {
            Code = reader.ReadString(body, "code"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            DocumentId = reader.ReadGuid(body, "document_id"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
            ReviewDueDate = reader.ReadDateOnly(body, "review_due_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a change.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateProcedureCommand> ChangeAsync(Guid id, JsonElement body, IValidator<UpdateProcedureCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateProcedureCommand
        {
            Id = id,
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            DocumentId = reader.ReadGuid(body, "document_id"),
            OwnerId = reader.ReadGuid(body, "owner_id"),
            ReviewDueDate = reader.ReadDateOnly(body, "review_due_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a rejection.</summary>
    /// <param name="id">The record.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectProcedureCommand> RejectionAsync(Guid id, JsonElement body, IValidator<RejectProcedureCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectProcedureCommand { Id = id, Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
