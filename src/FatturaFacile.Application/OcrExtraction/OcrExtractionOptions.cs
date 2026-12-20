// <copyright file="OcrExtractionOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>The settings of the document extraction (section "OcrExtraction").</summary>
public sealed class OcrExtractionOptions
{
    /// <summary>The configuration section name.</summary>
    public const string SectionName = "OcrExtraction";

    /// <summary>Gets or sets the domain of the inbound e-mail addresses of the companies.</summary>
    public string InboundEmailDomain { get; set; } = "inbox.fatturafacile.local";

    /// <summary>Gets or sets the secret the mail gateway signs its calls with (HMAC-SHA256 of the body); a blank secret refuses every call.</summary>
    public string? InboundWebhookSecret { get; set; }

    /// <summary>Gets or sets the seconds a signed call stays valid when it carries a timestamp.</summary>
    public int InboundToleranceSeconds { get; set; } = 300;

    /// <summary>Gets or sets the largest attachment of an e-mail, in bytes.</summary>
    public int InboundMaxAttachmentBytes { get; set; } = 15 * 1024 * 1024;

    /// <summary>Gets or sets the minutes the signed link of a source file works.</summary>
    public int DownloadLinkMinutes { get; set; } = 15;
}
