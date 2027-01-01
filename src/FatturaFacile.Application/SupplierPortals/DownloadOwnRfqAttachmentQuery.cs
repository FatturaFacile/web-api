// <copyright file="DownloadOwnRfqAttachmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>One tender document; the download is logged.</summary>
/// <param name="Token">The session token.</param>
/// <param name="RfqId">The request.</param>
/// <param name="AttachmentId">The document.</param>
/// <param name="Client">The caller.</param>
public sealed record DownloadOwnRfqAttachmentQuery(string? Token, Guid RfqId, Guid AttachmentId, SupplierPortalClient? Client) : IRequest<RfqFile>;
