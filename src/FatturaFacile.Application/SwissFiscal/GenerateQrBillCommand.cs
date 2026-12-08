// <copyright file="GenerateQrBillCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SwissFiscal;

/// <summary>
/// Builds a Swiss QR-bill from its fields. Nothing is stored.
/// </summary>
public sealed record GenerateQrBillCommand : IRequest<QrBillDocument>
{
    /// <summary>Gets the creditor IBAN or QR-IBAN.</summary>
    public string? Iban { get; init; }

    /// <summary>Gets the currency, CHF or EUR.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the amount as a decimal text, empty for an open amount.</summary>
    public string? Amount { get; init; }

    /// <summary>Gets the reference type: QRR, SCOR or NON.</summary>
    public string? ReferenceType { get; init; }

    /// <summary>Gets the payment reference.</summary>
    public string? Reference { get; init; }

    /// <summary>Gets the unstructured message.</summary>
    public string? Message { get; init; }

    /// <summary>Gets the billing information.</summary>
    public string? BillInformation { get; init; }

    /// <summary>Gets the language of the slip.</summary>
    public string? Language { get; init; }

    /// <summary>Gets the requested format, "pdf" (default) or "json".</summary>
    public string? Format { get; init; }

    /// <summary>Gets the creditor.</summary>
    public QrBillParty? Creditor { get; init; }

    /// <summary>Gets the debtor, when known.</summary>
    public QrBillParty? Debtor { get; init; }
}
