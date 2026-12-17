// <copyright file="ConfirmOperationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>Confirms time and quantities of an operation.</summary>
public sealed record ConfirmOperationCommand : ICommand<ConfirmationOutcomeDto>, ITransactionalRequest
{
    /// <summary>Gets the order.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the order operation.</summary>
    public Guid OperationId { get; init; }

    /// <summary>Gets the setup minutes.</summary>
    public Optional<decimal?> SetupMinutes { get; init; }

    /// <summary>Gets the run minutes.</summary>
    public Optional<decimal?> RunMinutes { get; init; }

    /// <summary>Gets the labour minutes, setup plus run by default.</summary>
    public Optional<decimal?> LaborMinutes { get; init; }

    /// <summary>Gets the downtime minutes.</summary>
    public Optional<decimal?> DowntimeMinutes { get; init; }

    /// <summary>Gets the good quantity.</summary>
    public Optional<decimal?> GoodQuantity { get; init; }

    /// <summary>Gets the scrapped quantity.</summary>
    public Optional<decimal?> ScrapQuantity { get; init; }

    /// <summary>Gets the scrap reason.</summary>
    public Optional<string?> ScrapReason { get; init; }

    /// <summary>Gets a value indicating whether the operation is finished.</summary>
    public Optional<bool?> IsFinal { get; init; }

    /// <summary>Gets the posting date, today by default.</summary>
    public Optional<DateOnly?> PostingDate { get; init; }

    /// <summary>Gets the key that makes a retry post once.</summary>
    public Optional<Guid?> OperationPostingUuid { get; init; }
}
