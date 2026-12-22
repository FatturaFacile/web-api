// <copyright file="PortalTicketAttachmentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Portal;

/// <summary>
/// Represents a file attachment uploaded with a portal support ticket or reply.
/// </summary>
/// <param name="FileName">The original file name.</param>
/// <param name="ContentType">The MIME content type.</param>
/// <param name="Content">The file bytes.</param>
public sealed record PortalTicketAttachmentInput(
    string FileName,
    string ContentType,
    ReadOnlyMemory<byte> Content);
