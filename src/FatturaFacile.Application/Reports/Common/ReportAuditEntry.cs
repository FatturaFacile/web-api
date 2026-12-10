// <copyright file="ReportAuditEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Reports.Common;

/// <summary>
/// What a report audit trail entry records.
/// </summary>
/// <param name="EventType">The event, see "ReportAuditEvents".</param>
public sealed record ReportAuditEntry(string EventType)
{
    /// <summary>Gets the user the event concerns.</summary>
    public Guid? UserId { get; init; }

    /// <summary>Gets the delivery the event concerns.</summary>
    public Guid? DeliveryId { get; init; }

    /// <summary>Gets the address of the recipient.</summary>
    public string? RecipientEmail { get; init; }

    /// <summary>Gets the period key of the report.</summary>
    public string? PeriodKey { get; init; }

    /// <summary>Gets the details of the event.</summary>
    public IReadOnlyDictionary<string, object?>? Metadata { get; init; }
}
