// <copyright file="SafetySheetUploadRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.SafetySheets;

/// <summary>
/// The rules of the files uploaded as safety data sheets (the legacy "file", "mimes:pdf" and "max:20480" rules).
/// </summary>
public static class SafetySheetUploadRules
{
    /// <summary>
    /// The largest upload in kilobytes.
    /// </summary>
    public const int MaxKilobytes = 20480;

    /// <summary>
    /// The MIME type of a PDF file.
    /// </summary>
    public const string PdfMimeType = "application/pdf";

    /// <summary>
    /// Adds a failure when the file is missing, too large or not a PDF (by its extension and its first bytes).
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="file">The file, if any.</param>
    public static void Check<T>(ValidationContext<T> context, string field, SafetySheetFile? file)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        var label = field.Replace('_', ' ');
        if (file is null)
        {
            context.AddFailure(field, $"The {label} field is required.");
            return;
        }

        if (file.Content.Length > MaxKilobytes * 1024L)
        {
            context.AddFailure(field, $"The {label} field must not be greater than {MaxKilobytes.ToString(CultureInfo.InvariantCulture)} kilobytes.");
        }

        var isPdf = string.Equals(Path.GetExtension(file.FileName), ".pdf", StringComparison.OrdinalIgnoreCase)
            && file.Content.Span.StartsWith("%PDF-"u8);
        if (!isPdf)
        {
            context.AddFailure(field, $"The {label} field must be a file of type: pdf.");
        }
    }
}
