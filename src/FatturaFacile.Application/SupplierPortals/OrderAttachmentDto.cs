// <copyright file="OrderAttachmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A file of a purchase order shared with the supplier.</summary>
/// <param name="Id">The share.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="PurchaseOrderLineId">The line, empty for the whole order.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Title">The title.</param>
/// <param name="FileName">The file name.</param>
/// <param name="MimeType">The media type.</param>
/// <param name="Size">The size in bytes.</param>
/// <param name="SharedAt">When it was shared.</param>
public sealed record OrderAttachmentDto(Guid Id, Guid PurchaseOrderId, Guid? PurchaseOrderLineId, string Kind, string? Title, string FileName, string MimeType, long Size, DateTime? SharedAt);
