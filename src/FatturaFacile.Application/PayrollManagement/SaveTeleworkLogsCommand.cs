// <copyright file="SaveTeleworkLogsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Saves the days a frontier worker worked in Switzerland, in Italy or elsewhere: a day that is logged is replaced, the other days stay.</summary>
public sealed record SaveTeleworkLogsCommand : ICommand<FrontierTeleworkLogsDto>, ITransactionalRequest
{
    /// <summary>The maximum number of days a request may carry.</summary>
    public const int MaximumDays = 366;

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the calendar year the days belong to.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the days.</summary>
    public Optional<IReadOnlyList<FrontierWorkLogInput>?> Logs { get; init; }
}
