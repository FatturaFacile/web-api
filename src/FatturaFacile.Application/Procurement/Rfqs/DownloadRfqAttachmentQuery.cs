// <copyright file="DownloadRfqAttachmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Reads the stored file of an RFQ attachment.
/// </summary>
/// <param name="RfqId">The RFQ.</param>
/// <param name="AttachmentId">The attachment.</param>
public sealed record DownloadRfqAttachmentQuery(Guid RfqId, Guid AttachmentId) : IQuery<RfqFile>;
