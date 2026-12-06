// <copyright file="DeliveryNoteStatus.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The statuses of a delivery note ("delivery_notes.status") and their state machine (Laravel "DeliveryNoteStatus").
/// </summary>
/// <remarks>
/// A note is prepared as a draft, issued when the goods leave and invoiced once billed; a draft can be invoiced
/// directly. An invoiced note is final. Where the goods are lives in the shipping status, this is the document.
/// </remarks>
public static class DeliveryNoteStatus
{
    /// <summary>
    /// The note is being prepared and the goods did not leave.
    /// </summary>
    public const string Draft = "draft";

    /// <summary>
    /// The note was issued: the goods left with it.
    /// </summary>
    public const string Issued = "issued";

    /// <summary>
    /// The note was invoiced.
    /// </summary>
    public const string Invoiced = "invoiced";

    /// <summary>
    /// Gets the state machine of the delivery note statuses.
    /// </summary>
    public static DocumentStatusMachine Machine { get; } = new(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal)
    {
        [Draft] = [Issued, Invoiced],
        [Issued] = [Invoiced],
        [Invoiced] = [],
    });
}
