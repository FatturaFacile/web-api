// <copyright file="PrintDocumentData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Common.Models;
using FatturaFacile.Application.PrintDesigner;

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The data a template reads.</summary>
/// <param name="Variables">The variables by group, plus "_language" and the labels under "t".</param>
/// <param name="Language">The language of the document: it, de, fr or en.</param>
public sealed record PrintDocumentData(IReadOnlyDictionary<string, object?> Variables, string Language)
{
    /// <summary>Gets the logo of the company.</summary>
    public PrintImage? Logo { get; init; }

    /// <summary>Gets the Swiss QR-bill of the document.</summary>
    public PrintQrBillData? QrBill { get; init; }

    /// <summary>Gets the QR code of the QR-bill.</summary>
    public QrCodeMatrix? QrModules { get; init; }
}
