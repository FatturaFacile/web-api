// <copyright file="ArubaUploadFileRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The rules every invoice file sent to Aruba follows.</summary>
public static class ArubaUploadFileRules
{
    private const int BytesPerKilobyte = 1024;
    private const int MaxSenderVat = 20;

    /// <summary>Checks the file and the sender VAT number.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="context">The validation context to report the failures to.</param>
    /// <param name="fileName">The name of the file.</param>
    /// <param name="content">The file.</param>
    /// <param name="senderVat">The VAT number of the sender.</param>
    /// <param name="maxBytes">The largest file allowed, in bytes.</param>
    public static void Check<T>(ValidationContext<T> context, string? fileName, ReadOnlyMemory<byte>? content, string? senderVat, int maxBytes)
    {
        ArgumentNullException.ThrowIfNull(context);
        if (content is null || string.IsNullOrWhiteSpace(fileName))
        {
            context.AddFailure("file", "The file field is required.");
        }
        else if (content.Value.Length > maxBytes)
        {
            context.AddFailure("file", string.Create(CultureInfo.InvariantCulture, $"The file field must not be greater than {maxBytes / BytesPerKilobyte} kilobytes."));
        }

        if (senderVat is { Length: > MaxSenderVat })
        {
            context.AddFailure("sender_vat", "The sender vat field must not be greater than 20 characters.");
        }
    }
}
