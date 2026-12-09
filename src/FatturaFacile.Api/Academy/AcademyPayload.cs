// <copyright file="AcademyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Academy.Classroom;
using FluentValidation;

namespace FatturaFacile.Api.Academy;

/// <summary>
/// Reads the JSON bodies of the Academy, reporting values of the wrong type with the validation errors.
/// </summary>
public static class AcademyPayload
{
    /// <summary>Reads a new cohort.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateClassroomCohortCommand> CreateCohortAsync(
        JsonElement body,
        IValidator<CreateClassroomCohortCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateClassroomCohortCommand
        {
            Name = reader.ReadString(body, "name").Value,
            TrackIds = reader.ReadStringList(body, "track_ids").Value,
            DueDate = reader.ReadDateOnly(body, "due_date").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a join request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<JoinClassroomCommand> JoinAsync(JsonElement body, IValidator<JoinClassroomCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new JoinClassroomCommand(reader.ReadString(body, "join_code").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
