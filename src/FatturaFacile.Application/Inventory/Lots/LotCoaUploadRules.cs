// <copyright file="LotCoaUploadRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Inventory.SafetySheets;
using FluentValidation;

namespace FatturaFacile.Application.Inventory.Lots;

/// <summary>
/// The rules of the certificate of analysis file (the legacy "UploadLotCoaRequest": "file", "max:10240", "mimes:pdf,png,jpg,jpeg"). The
/// type is judged by the extension and by the first bytes of the file.
/// </summary>
public static class LotCoaUploadRules
{
    /// <summary>
    /// The largest file in kilobytes.
    /// </summary>
    public const int MaxKilobytes = 10240;

    /// <summary>
    /// Checks the uploaded file and reports every failure on the field.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The field name.</param>
    /// <param name="file">The file, or <see langword="null"/> when none was sent.</param>
    public static void Check<T>(ValidationContext<T> context, string field, SafetySheetFile? file)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        if (file is null)
        {
            context.AddFailure(field, $"The {field} field is required.");
            return;
        }

        if (file.Content.Length > MaxKilobytes * 1024L)
        {
            context.AddFailure(field, $"The {field} field must not be greater than {MaxKilobytes.ToString(CultureInfo.InvariantCulture)} kilobytes.");
        }

        if (!IsAllowed(file))
        {
            context.AddFailure(field, $"The {field} field must be a file of type: pdf, png, jpg, jpeg.");
        }
    }

    /// <summary>
    /// Gets the MIME type that an accepted extension stands for, so that a client cannot choose how the file is served back.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <returns>The MIME type.</returns>
    public static string MimeTypeOf(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
    {
        ".png" => "image/png",
        ".jpg" or ".jpeg" => "image/jpeg",
        _ => SafetySheetUploadRules.PdfMimeType,
    };

    private static bool IsAllowed(SafetySheetFile file)
    {
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        var head = file.Content.Span;
        return extension switch
        {
            ".pdf" => head.StartsWith("%PDF-"u8),
            ".png" => head.StartsWith(new byte[] { 0x89, 0x50, 0x4E, 0x47 }),
            ".jpg" or ".jpeg" => head.StartsWith(new byte[] { 0xFF, 0xD8, 0xFF }),
            _ => false,
        };
    }
}
