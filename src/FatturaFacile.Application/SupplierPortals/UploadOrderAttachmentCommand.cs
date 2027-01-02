// <copyright file="UploadOrderAttachmentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The buyer uploads a technical file and shares it.</summary>
/// <param name="OrderId">The order.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Title">The title.</param>
/// <param name="PurchaseOrderLineId">The line.</param>
/// <param name="FileName">The file name.</param>
/// <param name="Content">The file.</param>
public sealed record UploadOrderAttachmentCommand(Guid OrderId, string? Kind, string? Title, Guid? PurchaseOrderLineId, string? FileName, ReadOnlyMemory<byte> Content) : IRequest<OrderAttachmentDto>;
