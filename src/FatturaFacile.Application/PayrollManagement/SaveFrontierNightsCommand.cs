// <copyright file="SaveFrontierNightsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Saves the nights a frontier worker spent away from home in a year.</summary>
public sealed record SaveFrontierNightsCommand : ICommand<FrontierNightsDto>, ITransactionalRequest
{
    /// <summary>Gets the first year that can be saved.</summary>
    public const int MinimumYear = 2024;

    /// <summary>Gets the last year that can be saved.</summary>
    public const int MaximumYear = 2100;

    /// <summary>Gets the most nights a year can have.</summary>
    public const int MaximumNights = 366;

    /// <summary>Gets the employee from the route.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the nights away from home.</summary>
    public Optional<int?> NightsAway { get; init; }
}
