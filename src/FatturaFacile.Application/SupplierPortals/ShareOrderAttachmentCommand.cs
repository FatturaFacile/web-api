// <copyright file="ShareOrderAttachmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Shares a file already attached to the order, for a line or the whole order.</summary>
/// <param name="OrderId">The order.</param>
/// <param name="Input">The share.</param>
public sealed record ShareOrderAttachmentCommand(Guid OrderId, ShareOrderAttachmentInput Input) : IRequest<OrderAttachmentDto>;
