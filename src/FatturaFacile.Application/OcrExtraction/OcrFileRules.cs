// <copyright file="OcrFileRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentManagement;
using FluentValidation;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Which files the capture and the inbound e-mail accept.</summary>
public static class OcrFileRules
{
    /// <summary>The largest accepted file or page, in kilobytes.</summary>
    public const int MaxKilobytes = 15360;

    /// <summary>The largest number of pages of a capture.</summary>
    public const int MaxPages = 20;

    /// <summary>Gets the extensions of the file of a capture.</summary>
    public static IReadOnlyList<string> CaptureFile { get; } = ["jpg", "jpeg", "png", "webp", "pdf"];

    /// <summary>Gets the extensions of the pages of a capture.</summary>
    public static IReadOnlyList<string> CapturePages { get; } = ["jpg", "jpeg", "png"];

    /// <summary>Gets the extensions of the attachments an e-mail may carry.</summary>
    public static IReadOnlyList<string> Attachments { get; } = ["pdf", "xml", "png", "jpg", "jpeg", "webp"];

    /// <summary>Gets the content types an e-mail attachment may declare.</summary>
    public static IReadOnlyList<string> AttachmentContentTypes { get; } =
        ["application/pdf", "application/xml", "text/xml", "image/png", "image/jpeg", "image/webp"];

    /// <summary>Checks one page of a capture: its type, its size and that it can be embedded in a PDF file.</summary>
    /// <typeparam name="T">The type of the validated request.</typeparam>
    /// <param name="page">The page.</param>
    /// <param name="field">The name of the field, such as "pages.0".</param>
    /// <param name="context">The validation context.</param>
    public static void CheckPage<T>(DmsUpload page, string field, ValidationContext<T> context)
    {
        ArgumentNullException.ThrowIfNull(page);
        ArgumentNullException.ThrowIfNull(field);
        ArgumentNullException.ThrowIfNull(context);
        if (page.Content.Length > MaxKilobytes * 1024L)
        {
            context.AddFailure(field, $"The {field} field must not be greater than {MaxKilobytes} kilobytes.");
        }
        else if (DmsFileRules.ContentTypeOf(page, CapturePages) is null)
        {
            context.AddFailure(field, $"The {field} field must be a file of type: {string.Join(", ", CapturePages)}.");
        }
        else if (!OcrPageBundler.TryDescribe(page, out _))
        {
            context.AddFailure(field, $"The {field} field must be a picture in grey or colour of 8 bits per channel that is not interlaced.");
        }
    }
}
