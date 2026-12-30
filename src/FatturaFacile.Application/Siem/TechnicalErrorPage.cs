// <copyright file="TechnicalErrorPage.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>A page of errors with its paging data.</summary>
/// <param name="Data">The errors and the series.</param>
/// <param name="Meta">The paging data.</param>
public sealed record TechnicalErrorPage(TechnicalErrorSearchDto Data, IReadOnlyDictionary<string, object?> Meta);
