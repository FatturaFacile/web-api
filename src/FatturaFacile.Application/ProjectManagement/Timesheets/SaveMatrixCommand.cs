// <copyright file="SaveMatrixCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Saves the whole grid of the week of the caller.</summary>
public sealed record SaveMatrixCommand : ICommand<MatrixDto>, ITransactionalRequest
{
    /// <summary>Gets the ISO week.</summary>
    public Optional<string?> WeekIso { get; init; }

    /// <summary>Gets whether the rows were sent.</summary>
    public Optional<bool?> HasRows { get; init; }

    /// <summary>Gets the rows.</summary>
    public IReadOnlyList<MatrixRowInput> Rows { get; init; } = [];
}
