// <copyright file="DispatchImageInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiOrchestrator.Dispatch;

/// <summary>
/// An image or a PDF, as sent.
/// </summary>
/// <param name="MimeType">The media type.</param>
/// <param name="Base64">The content, base64 encoded.</param>
public sealed record DispatchImageInput(string? MimeType, string? Base64);
