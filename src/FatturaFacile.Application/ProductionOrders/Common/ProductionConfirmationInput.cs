// <copyright file="ProductionConfirmationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>The times and quantities of an operation confirmation, from any source.</summary>
public sealed record ProductionConfirmationInput
{
    /// <summary>Gets the setup minutes.</summary>
    public decimal SetupMinutes { get; init; }

    /// <summary>Gets the run minutes.</summary>
    public decimal RunMinutes { get; init; }

    /// <summary>Gets the labour minutes; setup plus run when absent.</summary>
    public decimal? LaborMinutes { get; init; }

    /// <summary>Gets the downtime minutes.</summary>
    public decimal DowntimeMinutes { get; init; }

    /// <summary>Gets the good pieces.</summary>
    public decimal GoodQuantity { get; init; }

    /// <summary>Gets the scrapped pieces.</summary>
    public decimal ScrapQuantity { get; init; }

    /// <summary>Gets the reason of the scrap.</summary>
    public string? ScrapReason { get; init; }

    /// <summary>Gets a value indicating whether the operation is completed.</summary>
    public bool IsFinal { get; init; }

    /// <summary>Gets the posting date; today when absent.</summary>
    public DateOnly? PostingDate { get; init; }

    /// <summary>Gets the identifier that makes a repeated posting recognizable.</summary>
    public Guid? PostingUuid { get; init; }
}
