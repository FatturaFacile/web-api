// <copyright file="DownloadRfqPortalAttachmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Reads the stored file of an attachment the invited supplier can see.
/// </summary>
/// <param name="Token">The invitation token.</param>
/// <param name="AttachmentId">The attachment.</param>
public sealed record DownloadRfqPortalAttachmentQuery(string? Token, Guid AttachmentId) : IQuery<RfqFile>;
