// <copyright file="SaveWorkCalendarCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Saves the hours planned by month for a construction agreement; a month that is already planned is replaced.</summary>
public sealed record SaveWorkCalendarCommand : ICommand<WorkCalendarSavedDto>, ITransactionalRequest
{
    /// <summary>Gets the most months one request can plan.</summary>
    public const int MaximumMonths = 24;

    /// <summary>Gets the code of the collective agreement.</summary>
    public Optional<string?> AgreementCode { get; init; }

    /// <summary>Gets the months.</summary>
    public Optional<IReadOnlyList<WorkCalendarMonthInput>?> Months { get; init; }
}
