// <copyright file="OperationConfirmationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionOrders;

/// <summary>A confirmation of an operation.</summary>
public sealed record OperationConfirmationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the number.</summary>
    public string ConfirmationNumber { get; init; } = string.Empty;

    /// <summary>Gets the order.</summary>
    public Guid ProductionOrderId { get; init; }

    /// <summary>Gets the order operation.</summary>
    public Guid ProductionOrderOperationId { get; init; }

    /// <summary>Gets the client posting key.</summary>
    public Guid? PostingUuid { get; init; }

    /// <summary>Gets the setup minutes.</summary>
    public decimal SetupMinutes { get; init; }

    /// <summary>Gets the run minutes.</summary>
    public decimal RunMinutes { get; init; }

    /// <summary>Gets the labour minutes.</summary>
    public decimal LaborMinutes { get; init; }

    /// <summary>Gets the downtime minutes.</summary>
    public decimal DowntimeMinutes { get; init; }

    /// <summary>Gets the good quantity.</summary>
    public decimal GoodQuantity { get; init; }

    /// <summary>Gets the scrapped quantity.</summary>
    public decimal ScrapQuantity { get; init; }

    /// <summary>Gets the scrap reason.</summary>
    public string? ScrapReason { get; init; }

    /// <summary>Gets a value indicating whether it finishes the operation.</summary>
    public bool IsFinal { get; init; }

    /// <summary>Gets the labour cost.</summary>
    public decimal LaborCost { get; init; }

    /// <summary>Gets the overhead cost.</summary>
    public decimal OverheadCost { get; init; }

    /// <summary>Gets the posting date.</summary>
    public DateOnly PostingDate { get; init; }

    /// <summary>Gets the journal entry.</summary>
    public Guid? JournalEntryId { get; init; }

    /// <summary>Gets the confirmation instant.</summary>
    public DateTime ConfirmedAt { get; init; }
}
