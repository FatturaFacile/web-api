// <copyright file="RmaSourceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// An invoice or a sales order a customer can return goods against (Laravel "RmaService::sources").
/// </summary>
/// <param name="Type">"invoice" or "sales_order".</param>
/// <param name="Id">The document.</param>
/// <param name="Number">The number of the document.</param>
/// <param name="Date">The date of the document.</param>
/// <param name="WithinWindow">Whether the return window of the settings is still open.</param>
/// <param name="Lines">The lines of the document with a product.</param>
public sealed record RmaSourceDto(
    string Type,
    Guid Id,
    string Number,
    DateOnly Date,
    bool WithinWindow,
    IReadOnlyList<RmaSourceLineDto> Lines);
