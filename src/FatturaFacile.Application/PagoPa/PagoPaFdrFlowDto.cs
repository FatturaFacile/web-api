// <copyright file="PagoPaFdrFlowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>A flow of the settlement.</summary>
public sealed record PagoPaFdrFlowDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the identifier of the flow at the payment service provider.</summary>
    public string FlowId { get; init; } = string.Empty;

    /// <summary>Gets the date of the flow.</summary>
    public DateOnly FlowDate { get; init; }

    /// <summary>Gets the payment service provider.</summary>
    public string? PspId { get; init; }

    /// <summary>Gets the name of the payment service provider.</summary>
    public string? PspName { get; init; }

    /// <summary>Gets the unique regulation identifier.</summary>
    public string Iur { get; init; } = string.Empty;

    /// <summary>Gets the date the money moved.</summary>
    public DateOnly? RegulationDate { get; init; }

    /// <summary>Gets the number of payments the flow states.</summary>
    public int TotalPaymentsCount { get; init; }

    /// <summary>Gets the total the flow states, in cents.</summary>
    public long TotalAmountCents { get; init; }

    /// <summary>Gets the bank credit the flow was matched with.</summary>
    public Guid? MatchedBankTransactionId { get; init; }

    /// <summary>Gets where the flow stands.</summary>
    public string ReconciliationStatus { get; init; } = string.Empty;

    /// <summary>Gets the difference between the bank credit and the flow, in cents.</summary>
    public long DiscrepancyCents { get; init; }

    /// <summary>Gets what was found wrong.</summary>
    public IReadOnlyList<string> DiscrepancyNotes { get; init; } = [];

    /// <summary>Gets the payment lines; <see langword="null"/> in a list.</summary>
    public IReadOnlyList<PagoPaFdrItemDto>? Items { get; init; }
}
