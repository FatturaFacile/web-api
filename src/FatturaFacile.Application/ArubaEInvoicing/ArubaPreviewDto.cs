// <copyright file="ArubaPreviewDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The read-only page of an invoice.</summary>
/// <param name="Html">The HTML of the page; every value in it is encoded.</param>
public sealed record ArubaPreviewDto(string Html);
