// <copyright file="OrderCollaborationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The fixed lists and small calculations of the order collaboration.</summary>
public static class OrderCollaborationRules
{
    /// <summary>A proposal waiting for the buyer.</summary>
    public const string Pending = "PENDING";

    /// <summary>A proposal applied to the order.</summary>
    public const string Approved = "APPROVED";

    /// <summary>A proposal refused by the buyer.</summary>
    public const string Rejected = "REJECTED";

    /// <summary>A proposal taken back by the supplier.</summary>
    public const string Withdrawn = "WITHDRAWN";

    /// <summary>The largest attachment, in bytes.</summary>
    public const long MaxAttachmentBytes = 20L * 1024 * 1024;

    /// <summary>Gets the proposal statuses.</summary>
    public static IReadOnlyList<string> Statuses { get; } = [Pending, Approved, Rejected, Withdrawn];

    /// <summary>Gets the order statuses a supplier sees.</summary>
    public static IReadOnlyList<string> VisibleOrderStatuses { get; } =
    [
        PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.PartiallyReceived, PurchaseOrderStatus.Received,
        PurchaseOrderStatus.Closed, PurchaseOrderStatus.Cancelled,
    ];

    /// <summary>Gets the order statuses on which a supplier may propose changes.</summary>
    public static IReadOnlyList<string> CollaborationStatuses { get; } =
        [PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.PartiallyReceived];

    /// <summary>Gets the kinds of a shared file.</summary>
    public static IReadOnlyList<string> AttachmentKinds { get; } = ["drawing", "specification", "certificate", "other"];

    /// <summary>Gets the file extensions that can be shared.</summary>
    public static IReadOnlyList<string> AttachmentExtensions { get; } =
        [".pdf", ".png", ".jpg", ".jpeg", ".dxf", ".dwg", ".step", ".stp", ".iges", ".igs", ".zip", ".txt"];

    /// <summary>The change from one value to another in percent, with four decimals.</summary>
    /// <param name="original">The current value.</param>
    /// <param name="proposed">The proposed value.</param>
    /// <returns>The percentage, or nothing when the current value is not positive.</returns>
    public static string? Percent(decimal original, decimal proposed) =>
        original <= 0m ? null : ProcurementDecimal.Text((proposed - original) * 100m / original, 4);

    /// <summary>The change of a date in days.</summary>
    /// <param name="original">The current date.</param>
    /// <param name="proposed">The proposed date.</param>
    /// <returns>The days, or nothing when either date is missing.</returns>
    public static int? Days(DateOnly? original, DateOnly? proposed) =>
        original is { } from && proposed is { } to ? to.DayNumber - from.DayNumber : null;

    /// <summary>The media type of a shared file, from its extension.</summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The media type.</returns>
    public static string MimeType(string fileName) => Path.GetExtension(fileName).ToUpperInvariant() switch
    {
        ".PDF" => "application/pdf",
        ".PNG" => "image/png",
        ".JPG" or ".JPEG" => "image/jpeg",
        ".TXT" => "text/plain",
        ".ZIP" => "application/zip",
        _ => "application/octet-stream",
    };
}
