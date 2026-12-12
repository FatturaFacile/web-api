// <copyright file="ListF24TaxCodesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Lists the tax codes.</summary>
/// <param name="Section">The section to keep.</param>
public sealed record ListF24TaxCodesQuery(string? Section) : IQuery<IReadOnlyList<F24TaxCodeDto>>;
