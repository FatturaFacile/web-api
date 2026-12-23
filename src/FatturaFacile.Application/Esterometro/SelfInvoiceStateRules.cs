// <copyright file="SelfInvoiceStateRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The statuses in which each operation on a self-invoice is allowed.</summary>
public static class SelfInvoiceStateRules
{
    private static readonly string[] Editable =
    [
        SelfInvoiceStatuses.Draft,
        SelfInvoiceStatuses.Validated,
        SelfInvoiceStatuses.RejectedNs,
        SelfInvoiceStatuses.FailedTransmission,
    ];

    private static readonly string[] Transmitted =
    [
        SelfInvoiceStatuses.PendingSend,
        SelfInvoiceStatuses.SentToSdi,
        SelfInvoiceStatuses.DeliveredRc,
        SelfInvoiceStatuses.RejectedNs,
    ];

    /// <summary>
    /// Gets the receipt codes that can be recorded by hand: the SDI codes plus the customer outcomes (NEC1, NEC2, EC) and SE.
    /// </summary>
    public static IReadOnlyList<string> ReceiptCodes { get; } = [.. SdiNotificationTypes.All, "NEC1", "NEC2", "EC", "SE"];

    /// <summary>Gets a value indicating whether the self-invoice can be edited or validated: it was not handed to SDI, or it came back.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the status allows it.</returns>
    public static bool CanEdit(string status) => Editable.Contains(status, StringComparer.Ordinal);

    /// <summary>Gets a value indicating whether the VAT registers can be posted: the file was validated and the document is alive.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the status allows it.</returns>
    public static bool CanReconcile(string status) =>
        !string.Equals(status, SelfInvoiceStatuses.Draft, StringComparison.Ordinal) && !string.Equals(status, SelfInvoiceStatuses.Cancelled, StringComparison.Ordinal);

    /// <summary>Gets a value indicating whether a receipt of SDI can be recorded: the file was handed to SDI.</summary>
    /// <param name="status">The status.</param>
    /// <returns><see langword="true"/> when the status allows it.</returns>
    public static bool CanReceiveNotification(string status) => Transmitted.Contains(status, StringComparer.Ordinal);
}
