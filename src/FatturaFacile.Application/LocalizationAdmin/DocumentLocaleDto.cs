// <copyright file="DocumentLocaleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>The print language of a document.</summary>
/// <param name="Type">The document type.</param>
/// <param name="Id">The document.</param>
/// <param name="Locale">The frozen language.</param>
/// <param name="IsEditable">Whether it can still change (drafts only).</param>
public sealed record DocumentLocaleDto(string Type, Guid Id, string? Locale, bool IsEditable);
