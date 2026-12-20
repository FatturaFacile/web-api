// <copyright file="OcrSourceChannels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OcrExtraction;

/// <summary>Where the document of an extraction job came from.</summary>
public static class OcrSourceChannels
{
    /// <summary>A document of the document manager queued by a user.</summary>
    public const string Web = "web";

    /// <summary>A picture taken by a device.</summary>
    public const string Capture = "capture";

    /// <summary>An attachment of an e-mail sent to the inbound address of the company.</summary>
    public const string Email = "email";
}
