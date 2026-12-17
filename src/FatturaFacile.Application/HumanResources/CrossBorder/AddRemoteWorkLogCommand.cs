// <copyright file="AddRemoteWorkLogCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>Records remote work of an employee.</summary>
public sealed record AddRemoteWorkLogCommand : ICommand<RemoteWorkLogDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the day.</summary>
    public Optional<DateOnly?> WorkDate { get; init; }

    /// <summary>Gets the part of the day.</summary>
    public Optional<decimal?> DayFraction { get; init; }

    /// <summary>Gets the source.</summary>
    public Optional<string?> Source { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
