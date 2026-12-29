// <copyright file="OutboundAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>A file sent with a certified reply.</summary>
/// <param name="Name">The file name.</param>
/// <param name="MimeType">The media type.</param>
/// <param name="Content">The bytes.</param>
public sealed record OutboundAttachment(string Name, string MimeType, ReadOnlyMemory<byte> Content);
