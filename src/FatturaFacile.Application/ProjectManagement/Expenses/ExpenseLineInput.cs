// <copyright file="ExpenseLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.Expenses;

/// <summary>A line of an expense report as sent.</summary>
public sealed record ExpenseLineInput
{
    /// <summary>Gets the line to keep; none for a new line.</summary>
    public Optional<Guid?> Id { get; init; }

    /// <summary>Gets the day.</summary>
    public Optional<DateOnly?> ExpenseDate { get; init; }

    /// <summary>Gets the project.</summary>
    public Optional<Guid?> ProjectId { get; init; }

    /// <summary>Gets the WBS node.</summary>
    public Optional<Guid?> WbsNodeId { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<string?> CategoryCode { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the gross amount; mileage lines are priced by the server.</summary>
    public Optional<decimal?> Amount { get; init; }

    /// <summary>Gets the currency of the line; the currency of the report when left out.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the rate to the currency of the report.</summary>
    public Optional<decimal?> ExchangeRate { get; init; }

    /// <summary>Gets the VAT rate in percent.</summary>
    public Optional<decimal?> VatRate { get; init; }

    /// <summary>Gets whether the customer pays the line.</summary>
    public Optional<bool?> IsBillable { get; init; }

    /// <summary>Gets whether the employee is paid back.</summary>
    public Optional<bool?> IsReimbursable { get; init; }

    /// <summary>Gets the kilometres.</summary>
    public Optional<decimal?> MileageKm { get; init; }

    /// <summary>Gets the rate per kilometre.</summary>
    public Optional<decimal?> MileageRate { get; init; }
}
