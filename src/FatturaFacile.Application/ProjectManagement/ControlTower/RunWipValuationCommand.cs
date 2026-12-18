// <copyright file="RunWipValuationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Computes the estimate at completion of a project and values its work in progress under the Swiss or Italian standard.</summary>
public sealed record RunWipValuationCommand : ICommand<WipValuationDto>, ITransactionalRequest
{
    /// <summary>Gets the project.</summary>
    public Guid ProjectId { get; init; }

    /// <summary>Gets the country of the standard: CH or IT.</summary>
    public Optional<string?> CountryCode { get; init; }

    /// <summary>Gets the valuation date.</summary>
    public Optional<DateOnly?> AsOfDate { get; init; }

    /// <summary>Gets the planned value.</summary>
    public Optional<decimal?> PvBcws { get; init; }

    /// <summary>Gets the earned value.</summary>
    public Optional<decimal?> EvBcwp { get; init; }

    /// <summary>Gets the amount invoiced so far.</summary>
    public Optional<decimal?> BilledToDate { get; init; }

    /// <summary>Gets a value indicating whether the contract lasts more than a year; true when not sent.</summary>
    public Optional<bool?> IsUltraAnnual { get; init; }
}
