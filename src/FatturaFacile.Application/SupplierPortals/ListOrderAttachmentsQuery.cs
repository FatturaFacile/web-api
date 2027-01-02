// <copyright file="ListOrderAttachmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The files shared on a purchase order.</summary>
/// <param name="OrderId">The order.</param>
public sealed record ListOrderAttachmentsQuery(Guid OrderId) : IRequest<IReadOnlyList<OrderAttachmentDto>>;
