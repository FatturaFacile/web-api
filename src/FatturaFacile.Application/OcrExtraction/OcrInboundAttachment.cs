// <copyright file="OcrInboundAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>An attachment of an inbound e-mail.</summary>
/// <param name="FileName">The name of the file.</param>
/// <param name="ContentType">The content type the gateway declared.</param>
/// <param name="ContentBase64">The content, in base64.</param>
public sealed record OcrInboundAttachment(string? FileName, string? ContentType, string? ContentBase64);
