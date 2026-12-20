// <copyright file="OcrJobDetailDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>An extraction job with what was read, the review and the link to the source file.</summary>
public sealed record OcrJobDetailDto
{
    /// <summary>Gets the job.</summary>
    public OcrJobDto Job { get; init; } = new();

    /// <summary>Gets what the engine read: header, vendor, totals, lines and an excerpt of the text.</summary>
    public JsonNode Extracted { get; init; } = new JsonObject();

    /// <summary>Gets the review saved without confirming.</summary>
    public JsonNode? Draft { get; init; }

    /// <summary>Gets the confirmed review.</summary>
    public JsonNode? Reviewed { get; init; }

    /// <summary>Gets the name of the source file.</summary>
    public string? FileName { get; init; }

    /// <summary>Gets the content type of the source file.</summary>
    public string? MimeType { get; init; }

    /// <summary>Gets the signed link of the source file, which stops working after a few minutes.</summary>
    public string? SourceUrl { get; init; }

    /// <summary>Gets the reference the device gave to the capture.</summary>
    public string? ClientReference { get; init; }

    /// <summary>Gets the device that took the picture.</summary>
    public string? Device { get; init; }

    /// <summary>Gets when the picture was taken.</summary>
    public DateTime? CapturedAt { get; init; }

    /// <summary>Gets the sender of the e-mail.</summary>
    public string? SenderEmail { get; init; }

    /// <summary>Gets why the document was rejected.</summary>
    public string? RejectionReason { get; init; }

    /// <summary>Gets how many times the engines ran.</summary>
    public int Attempts { get; init; }
}
