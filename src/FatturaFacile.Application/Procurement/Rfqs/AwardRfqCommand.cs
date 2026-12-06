// <copyright file="AwardRfqCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Awards an RFQ to one bid (full award) or to the best bid line of each RFQ line (split award) and generates a draft
/// purchase order per winning supplier (Laravel "AwardRfqCommand").
/// </summary>
/// <param name="Id">The RFQ.</param>
public sealed record AwardRfqCommand(Guid Id) : ICommand<AwardRfqResult>, ITransactionalRequest
{
    /// <summary>
    /// The award mode of a full award.
    /// </summary>
    public const string FullMode = "full";

    /// <summary>
    /// The award mode of a split award.
    /// </summary>
    public const string SplitMode = "split";

    /// <summary>
    /// Gets the award mode ("full" when omitted).
    /// </summary>
    public string? AwardMode { get; init; }

    /// <summary>
    /// Gets the winning supplier of a full award, if the bid is not named.
    /// </summary>
    public Guid? SupplierId { get; init; }

    /// <summary>
    /// Gets the winning bid of a full award ("bid_id", or the legacy "supplier_quote_id").
    /// </summary>
    public Guid? BidId { get; init; }

    /// <summary>
    /// Gets a value indicating whether the request uses the legacy shape (a quote and no award mode), which is answered with the
    /// purchase order alone.
    /// </summary>
    public bool IsLegacyShape { get; init; }

    /// <summary>
    /// Gets the allocations of a split award.
    /// </summary>
    public IReadOnlyList<RfqLineAward> LineAwards { get; init; } = [];

    /// <summary>
    /// Gets the delivery day the buyer asks for.
    /// </summary>
    public DateOnly? ExpectedDeliveryDate { get; init; }

    /// <summary>
    /// Gets the notes of the generated orders.
    /// </summary>
    public string? Notes { get; init; }

    /// <summary>
    /// Gets a value indicating whether this is a split award.
    /// </summary>
    public bool IsSplit => string.Equals(AwardMode, SplitMode, StringComparison.Ordinal);
}
