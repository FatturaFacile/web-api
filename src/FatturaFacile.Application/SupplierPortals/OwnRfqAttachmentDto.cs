// <copyright file="OwnRfqAttachmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A tender document.</summary>
/// <param name="Id">The document.</param>
/// <param name="FileName">The name.</param>
/// <param name="MimeType">The type.</param>
/// <param name="SizeBytes">The size.</param>
public sealed record OwnRfqAttachmentDto(Guid Id, string FileName, string MimeType, long SizeBytes);
