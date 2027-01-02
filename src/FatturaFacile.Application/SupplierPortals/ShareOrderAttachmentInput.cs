// <copyright file="ShareOrderAttachmentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Shares a file already attached to an order.</summary>
/// <param name="AttachmentId">A shared file of the order.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Title">The title.</param>
/// <param name="PurchaseOrderLineId">The line it belongs to.</param>
public sealed record ShareOrderAttachmentInput(Guid AttachmentId, string? Kind, string? Title, Guid? PurchaseOrderLineId);
