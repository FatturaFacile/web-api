// <copyright file="ReceivePassiveInvoiceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Validates <see cref="ReceivePassiveInvoiceCommand"/> with the rules of Laravel "UploadPassiveInvoiceRequest": the "file" is
/// an ".xml", ".p7m" or ".txt" file of at most 10240 kilobytes.
/// </summary>
public sealed class ReceivePassiveInvoiceCommandValidator : PassiveInvoiceFileValidator<ReceivePassiveInvoiceCommand>
{
    private static readonly string[] Extensions = [".xml", ".txt", ".p7m"];

    /// <summary>
    /// Initializes a new instance of the <see cref="ReceivePassiveInvoiceCommandValidator"/> class.
    /// </summary>
    public ReceivePassiveInvoiceCommandValidator()
        : base(c => c.Content, c => c.FileName, "file", Extensions)
    {
    }
}
