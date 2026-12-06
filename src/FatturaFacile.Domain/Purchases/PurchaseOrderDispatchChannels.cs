// <copyright file="PurchaseOrderDispatchChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Purchases;

/// <summary>
/// How a purchase order or a reminder reaches the supplier (Laravel "PurchaseOrderDispatchChannel").
/// </summary>
public static class PurchaseOrderDispatchChannels
{
    /// <summary>
    /// A PDF document (no recipient needed).
    /// </summary>
    public const string Pdf = "pdf";

    /// <summary>
    /// An e-mail message.
    /// </summary>
    public const string Email = "email";

    /// <summary>
    /// An EDI message.
    /// </summary>
    public const string Edi = "edi";

    /// <summary>
    /// A Peppol document.
    /// </summary>
    public const string Peppol = "peppol";

    /// <summary>
    /// Gets every known channel.
    /// </summary>
    public static IReadOnlyList<string> All { get; } = [Pdf, Email, Edi, Peppol];

    /// <summary>
    /// Determines whether a value is a known channel.
    /// </summary>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when the value is a known channel.</returns>
    public static bool IsValid(string? value) => value is not null && All.Contains(value, StringComparer.Ordinal);

    /// <summary>
    /// Gets the channel a reminder uses: the channel the order was dispatched through, e-mail when there is none or when it
    /// was a PDF (a PDF cannot carry a reminder).
    /// </summary>
    /// <param name="dispatchChannel">The dispatch channel of the order, or <see langword="null"/>.</param>
    /// <returns>The reminder channel.</returns>
    public static string ForReminder(string? dispatchChannel) =>
        !IsValid(dispatchChannel) || string.Equals(dispatchChannel, Pdf, StringComparison.Ordinal) ? Email : dispatchChannel!;
}
