// <copyright file="CalculateShortTimeClaimCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Calculates the compensation of a month of a short-time work case, replacing the claim of the month that was not applied yet.</summary>
public sealed record CalculateShortTimeClaimCommand : ICommand<PayrollShortTimeClaimDto>, ITransactionalRequest
{
    /// <summary>The most employees of a claim.</summary>
    public const int MaximumEmployees = 1000;

    /// <summary>The most hours of a month.</summary>
    public const decimal MaximumHours = 400m;

    /// <summary>Gets the case.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the calendar year of the claim; the current year when absent.</summary>
    public Optional<int?> Year { get; init; }

    /// <summary>Gets the month of the claim; the current month when absent.</summary>
    public Optional<int?> Month { get; init; }

    /// <summary>Gets the hours of the employees.</summary>
    public IReadOnlyList<ShortTimeEmployeeInput>? Employees { get; init; }
}
