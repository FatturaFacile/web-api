// <copyright file="TaxWordingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>The mandatory invoice wording.</summary>
/// <param name="Requested">In the language of the request.</param>
/// <param name="Document">In the language of the document.</param>
/// <param name="All">By language.</param>
public sealed record TaxWordingsDto(
    TaxWordingDto Requested,
    TaxWordingDto Document,
    IReadOnlyDictionary<string, string> All);
