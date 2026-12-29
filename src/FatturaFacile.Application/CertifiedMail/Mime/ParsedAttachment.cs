// <copyright file="ParsedAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail.Mime;

/// <summary>
/// A file of a message.
/// </summary>
/// <param name="Name">File name.</param>
/// <param name="MimeType">Media type.</param>
/// <param name="Content">Bytes.</param>
/// <param name="Inline">Whether shown inline.</param>
public sealed record ParsedAttachment(string Name, string MimeType, ReadOnlyMemory<byte> Content, bool Inline);
