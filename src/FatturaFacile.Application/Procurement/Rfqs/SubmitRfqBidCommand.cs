// <copyright file="SubmitRfqBidCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Saves a draft bid, or submits or revises the bid, of an invited supplier (Laravel "SubmitExternalSupplierBidCommand").
/// </summary>
/// <param name="Token">The invitation token.</param>
public sealed record SubmitRfqBidCommand(string? Token) : ICommand<RfqBidDto>, ITransactionalRequest
{
    /// <summary>
    /// The action that saves the bid as a draft.
    /// </summary>
    public const string DraftAction = "draft";

    /// <summary>
    /// The action that submits (or revises) the bid.
    /// </summary>
    public const string SubmitAction = "submit";

    /// <summary>
    /// Gets the action ("submit" when omitted).
    /// </summary>
    public string? Action { get; init; }

    /// <summary>
    /// Gets the reference of the supplier quote.
    /// </summary>
    public string? QuoteReference { get; init; }

    /// <summary>
    /// Gets the currency code (the RFQ currency when omitted).
    /// </summary>
    public string? Currency { get; init; }

    /// <summary>
    /// Gets the exchange rate to the RFQ currency (looked up when omitted).
    /// </summary>
    public decimal? ExchangeRateToRfq { get; init; }

    /// <summary>
    /// Gets the payment terms in days (30 when omitted).
    /// </summary>
    public int? PaymentTermsDays { get; init; }

    /// <summary>
    /// Gets the incoterms.
    /// </summary>
    public string? Incoterms { get; init; }

    /// <summary>
    /// Gets the shipping cost.
    /// </summary>
    public decimal? ShippingCost { get; init; }

    /// <summary>
    /// Gets the customs duty in percent.
    /// </summary>
    public decimal? CustomsDutyPercent { get; init; }

    /// <summary>
    /// Gets the insurance cost.
    /// </summary>
    public decimal? InsuranceCost { get; init; }

    /// <summary>
    /// Gets the other landed charges.
    /// </summary>
    public decimal? OtherLandedCharges { get; init; }

    /// <summary>
    /// Gets the last day the bid is valid.
    /// </summary>
    public DateOnly? ValidUntil { get; init; }

    /// <summary>
    /// Gets the general notes.
    /// </summary>
    public string? GeneralNotes { get; init; }

    /// <summary>
    /// Gets the bid lines.
    /// </summary>
    public IReadOnlyList<RfqBidLineInput> Lines { get; init; } = [];

    /// <summary>
    /// Gets the quote document the supplier attaches.
    /// </summary>
    public RfqFile? QuoteAttachment { get; init; }

    /// <summary>
    /// Gets the IP address the bid comes from.
    /// </summary>
    public string? IpAddress { get; init; }

    /// <summary>
    /// Gets the user agent the bid comes from.
    /// </summary>
    public string? UserAgent { get; init; }

    /// <summary>
    /// Gets a value indicating whether the bid is submitted (not saved as a draft).
    /// </summary>
    public bool IsFinal => !string.Equals(Action, DraftAction, StringComparison.Ordinal);
}
