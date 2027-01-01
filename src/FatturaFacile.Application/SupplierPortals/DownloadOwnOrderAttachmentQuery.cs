// <copyright file="DownloadOwnOrderAttachmentQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Rfqs;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>One file shared on an order of the supplier.</summary>
/// <param name="Token">The session token.</param>
/// <param name="OrderId">The order.</param>
/// <param name="ShareId">The shared file.</param>
/// <param name="Client">The caller.</param>
public sealed record DownloadOwnOrderAttachmentQuery(string? Token, Guid OrderId, Guid ShareId, SupplierPortalClient? Client) : IRequest<RfqFile>;
