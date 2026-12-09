// <copyright file="SdiBulkResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sdi.Invoices;

/// <summary>
/// The outcome of a bulk transmission.
/// </summary>
/// <param name="Sent">How many invoices were transmitted.</param>
/// <param name="Failed">How many were not.</param>
/// <param name="Results">The outcome of each invoice, in the requested order.</param>
public sealed record SdiBulkResultDto(int Sent, int Failed, IReadOnlyList<SdiBulkItemDto> Results);
