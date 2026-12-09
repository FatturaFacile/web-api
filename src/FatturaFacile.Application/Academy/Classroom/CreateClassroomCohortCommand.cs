// <copyright file="CreateClassroomCohortCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// Creates a cohort led by the caller and assigns tracks to it.
/// </summary>
public sealed record CreateClassroomCohortCommand : ICommand<ClassroomCohortDto>, ITransactionalRequest
{
    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the tracks to assign, as received.</summary>
    public IReadOnlyList<string>? TrackIds { get; init; }

    /// <summary>Gets the due date of the assignments.</summary>
    public DateOnly? DueDate { get; init; }
}
