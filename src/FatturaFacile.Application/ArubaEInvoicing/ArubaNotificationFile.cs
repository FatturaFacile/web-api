// <copyright file="ArubaNotificationFile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>A notification of the SDI as Aruba keeps it.</summary>
/// <param name="Filename">The name of the notification file.</param>
/// <param name="NotifyType">The type, see <see cref="Domain.ArubaEInvoicing.ArubaNotificationTypes"/>.</param>
/// <param name="InvoiceFilename">The name of the invoice file the notification is about.</param>
/// <param name="SdiId">The identifier of the invoice at the SDI.</param>
/// <param name="Result">The result.</param>
/// <param name="OutcomeCode">The outcome code.</param>
/// <param name="NotifiedAt">When the SDI sent the notification.</param>
/// <param name="Xml">The XML of the notification.</param>
public sealed record ArubaNotificationFile(
    string Filename,
    string NotifyType,
    string? InvoiceFilename,
    string? SdiId,
    string? Result,
    string? OutcomeCode,
    DateTime NotifiedAt,
    string? Xml);
