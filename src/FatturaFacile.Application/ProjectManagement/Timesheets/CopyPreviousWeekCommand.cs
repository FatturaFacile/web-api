// <copyright file="CopyPreviousWeekCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Clones the rows of the previous week.</summary>
public sealed record CopyPreviousWeekCommand : ICommand<MatrixDto>, ITransactionalRequest
{
    /// <summary>Gets the ISO week.</summary>
    public Optional<string?> WeekIso { get; init; }

    /// <summary>Gets whether the hours are copied too.</summary>
    public Optional<bool?> IncludeHours { get; init; }
}
