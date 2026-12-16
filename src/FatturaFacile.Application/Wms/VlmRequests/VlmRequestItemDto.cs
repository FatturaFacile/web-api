// <copyright file="VlmRequestItemDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.VlmRequests;

/// <summary>
/// The stock item of a request in brief.
/// </summary>
/// <param name="Id">The stock item.</param>
/// <param name="Sku">The SKU.</param>
public sealed record VlmRequestItemDto(Guid Id, string Sku);
