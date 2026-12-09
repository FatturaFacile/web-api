// <copyright file="AiImage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Orchestration;

/// <summary>
/// An image or a PDF sent to a vision model.
/// </summary>
/// <param name="MimeType">The media type.</param>
/// <param name="Base64">The content, base64 encoded.</param>
public sealed record AiImage(string MimeType, string Base64);
