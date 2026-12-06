// <copyright file="RfqUploadRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// The rules of the files uploaded to an RFQ (Laravel "file", "max:10240" and "mimes" rules).
/// </summary>
public static class RfqUploadRules
{
    /// <summary>
    /// The largest upload in kilobytes.
    /// </summary>
    public const int MaxKilobytes = 10240;

    /// <summary>
    /// Gets the extensions an RFQ attachment may have.
    /// </summary>
    public static IReadOnlyList<string> AttachmentExtensions { get; } = ["pdf", "doc", "docx", "xls", "xlsx", "csv", "txt", "png", "jpg", "jpeg", "dwg", "dxf", "step", "stp", "zip"];

    /// <summary>
    /// Gets the extensions the quote file of a bid may have.
    /// </summary>
    public static IReadOnlyList<string> QuoteExtensions { get; } = ["pdf", "doc", "docx", "xls", "xlsx", "png", "jpg", "jpeg"];

    /// <summary>
    /// Adds a failure when an uploaded file is too large or of a type that is not allowed.
    /// </summary>
    /// <typeparam name="T">The validated type.</typeparam>
    /// <param name="context">The validation context.</param>
    /// <param name="field">The request field.</param>
    /// <param name="file">The file, if any.</param>
    /// <param name="extensions">The allowed extensions.</param>
    public static void Check<T>(ValidationContext<T> context, string field, RfqFile? file, IReadOnlyList<string> extensions)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(extensions);
        if (file is null)
        {
            return;
        }

        if (file.Content.Length > MaxKilobytes * 1024L)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must not be greater than {MaxKilobytes.ToString(CultureInfo.InvariantCulture)} kilobytes.");
        }

        var extension = Path.GetExtension(file.FileName).TrimStart('.').ToLowerInvariant();
        if (!extensions.Contains(extension, StringComparer.Ordinal))
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must be a file of type: {string.Join(", ", extensions)}.");
        }
    }
}
