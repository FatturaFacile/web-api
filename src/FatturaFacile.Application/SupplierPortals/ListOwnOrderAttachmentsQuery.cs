// <copyright file="ListOwnOrderAttachmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The files shared on an order of the supplier.</summary>
/// <param name="Token">The session token.</param>
/// <param name="OrderId">The order.</param>
public sealed record ListOwnOrderAttachmentsQuery(string? Token, Guid OrderId) : IRequest<IReadOnlyList<OrderAttachmentDto>>;
