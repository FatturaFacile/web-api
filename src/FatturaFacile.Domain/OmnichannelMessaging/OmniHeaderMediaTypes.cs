// <copyright file="OmniHeaderMediaTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The media of a template header.</summary>
public static class OmniHeaderMediaTypes
{
    /// <summary>No header.</summary>
    public const string None = "none";

    /// <summary>A PDF document.</summary>
    public const string DocumentPdf = "document_pdf";

    /// <summary>An image.</summary>
    public const string Image = "image";

    /// <summary>Gets every type.</summary>
    public static IReadOnlyList<string> All { get; } = [None, DocumentPdf, Image];
}
