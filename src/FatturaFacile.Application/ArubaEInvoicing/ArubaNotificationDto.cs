// <copyright file="ArubaNotificationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A notification of the SDI about an invoice.</summary>
public sealed record ArubaNotificationDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the invoice the notification is about.</summary>
    public Guid? TransmissionId { get; init; }

    /// <summary>Gets the direction of the invoice.</summary>
    public string Direction { get; init; } = string.Empty;

    /// <summary>Gets the type of the notification.</summary>
    public string NotifyType { get; init; } = string.Empty;

    /// <summary>Gets the name of the notification file.</summary>
    public string Filename { get; init; } = string.Empty;

    /// <summary>Gets the name of the invoice file.</summary>
    public string? InvoiceFilename { get; init; }

    /// <summary>Gets the identifier of the invoice at the SDI.</summary>
    public string? SdiId { get; init; }

    /// <summary>Gets the result.</summary>
    public string? Result { get; init; }

    /// <summary>Gets the outcome code.</summary>
    public string? OutcomeCode { get; init; }

    /// <summary>Gets when the SDI sent the notification.</summary>
    public DateTime? NotifiedAt { get; init; }

    /// <summary>Gets the XML of the notification, only when it was asked for.</summary>
    public string? XmlContent { get; init; }
}
